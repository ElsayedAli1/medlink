using AutoMapper;
using MedLink.Application.Common;
using MedLink.Application.Constants;
using MedLink.Application.DTOs.Patients;
using MedLink.Application.DTOs.Users;
using MedLink.Application.Interfaces.Repositories;
using MedLink.Application.Interfaces.Services;
using MedLink.Domain.Entities;
using MedLink.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Net;

namespace MedLink.Infrastructure.Identity;

public class PatientAccessService : IPatientAccessService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IMapper _mapper;
    private readonly IEmailService _emailService;
    private readonly ILogger<PatientAccessService> _logger;

    public PatientAccessService(
        IUnitOfWork unitOfWork,
        UserManager<ApplicationUser> userManager,
        IMapper mapper,
        IEmailService emailService,
        ILogger<PatientAccessService> logger)
    {
        _unitOfWork = unitOfWork;
        _userManager = userManager;
        _mapper = mapper;
        _emailService = emailService;
        _logger = logger;
    }
    // ===== 1) الملخص (وصول عادي) =====
    public async Task<ServiceResult<EmergencySummaryDto>> GetEmergencySummaryAsync(
        string nationalId, CurrentUser doctor)
    {
        if (doctor.Role != Roles.Doctor)
            return ServiceResult<EmergencySummaryDto>.Fail("للأطباء فقط", ServiceError.Forbidden);

        var patient = await _unitOfWork.Patients.FirstOrDefaultAsync(p => p.NationalId == nationalId);
        if (patient is null)
            return ServiceResult<EmergencySummaryDto>.Fail("المريض غير موجود", ServiceError.NotFound);

        await WriteLogAsync(patient.Id, doctor, AccessType.Normal, reason: null);

        return ServiceResult<EmergencySummaryDto>.Success(
            _mapper.Map<EmergencySummaryDto>(patient));
    }

    // ===== 2) الملف الكامل (وصول طارئ) =====
    public async Task<ServiceResult<FullProfileDto>> GetFullProfileAsync(
        string nationalId, string reason, CurrentUser doctor)
    {
        if (doctor.Role != Roles.Doctor)
            return ServiceResult<FullProfileDto>.Fail("للأطباء فقط", ServiceError.Forbidden);

        if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 10)
            return ServiceResult<FullProfileDto>.Fail("سبب الطوارئ إجباري (10 حروف على الأقل)");

        var patient = await _unitOfWork.Patients.FirstOrDefaultAsync(p => p.NationalId == nationalId);
        if (patient is null)
            return ServiceResult<FullProfileDto>.Fail("المريض غير موجود", ServiceError.NotFound);

        // نسجّل الأول، وبعدين نرجّع البيانات
        await WriteLogAsync(patient.Id, doctor, AccessType.Emergency, reason.Trim());
        await NotifyEmergencyAsync(patient, doctor, reason.Trim());
        var records = await _unitOfWork.MedicalRecords.FindAsync(
            r => r.PatientId == patient.Id,
            r => r.Hospital);

        var profile = new FullProfileDto
        {
            Summary = _mapper.Map<EmergencySummaryDto>(patient),
            Records = _mapper.Map<List<MedicalRecordDto>>(
                records.OrderByDescending(r => r.CreatedAt))
        };

        return ServiceResult<FullProfileDto>.Success(profile);
    }

    // ===== 3) المريض يشوف مين فتح ملفه =====
    public async Task<ServiceResult<PagedResult<AccessLogDto>>> GetMyAccessLogAsync(
     CurrentUser patientUser, PageRequest paging)
    {
        if (patientUser.Role != Roles.Patient)
            return ServiceResult<PagedResult<AccessLogDto>>.Fail(
                "للمرضى فقط", ServiceError.Forbidden);

        var user = await _userManager.FindByIdAsync(patientUser.Id);
        if (user is null)
            return ServiceResult<PagedResult<AccessLogDto>>.Fail(
                "الحساب غير موجود", ServiceError.NotFound);

        var patient = await _unitOfWork.Patients.FirstOrDefaultAsync(p => p.NationalId == user.NationalId);
        if (patient is null)
            return ServiceResult<PagedResult<AccessLogDto>>.Fail(
                "الملف الطبي غير موجود", ServiceError.NotFound);

        var (logs, total) = await _unitOfWork.AccessLogs.FindPagedAsync(
            a => a.PatientId == patient.Id,
            paging.Page,
            paging.PageSize,
            a => a.CreatedAt,
            descending: true,
            a => a.Hospital!);

        var userIds = logs.Select(l => l.AccessedByUserId).Distinct().ToList();
        var names = await _userManager.Users
            .Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName);

        var items = logs.Select(l => new AccessLogDto
        {
            AccessedAt = l.CreatedAt,
            AccessedByName = names.GetValueOrDefault(l.AccessedByUserId, "غير معروف"),
            HospitalName = l.Hospital?.Name,
            AccessType = l.AccessType,
            Reason = l.Reason
        }).ToList();

        return ServiceResult<PagedResult<AccessLogDto>>.Success(new PagedResult<AccessLogDto>
        {
            Items = items,
            Page = paging.Page,
            PageSize = paging.PageSize,
            TotalCount = total
        });
    }
    private async Task NotifyEmergencyAsync(Patient patient, CurrentUser doctor, string reason)
    {
        try
        {
            var account = await _userManager.FindByNameAsync(patient.NationalId);
            if (account is null || string.IsNullOrWhiteSpace(account.Email))
                return;

            var doctorAccount = await _userManager.FindByIdAsync(doctor.Id);
            var hospital = doctor.HospitalId.HasValue
                ? await _unitOfWork.Hospitals.GetByIdAsync(doctor.HospitalId.Value)
                : null;

            var body = $"""
                <div dir="rtl" style="font-family:Tahoma,Arial">
                  <h3>تنبيه أمني: تم فتح ملفك الطبي بوصول طارئ</h3>
                  <p>الطبيب: <b>{WebUtility.HtmlEncode(doctorAccount?.FullName ?? "غير معروف")}</b></p>
                  <p>المستشفى: <b>{WebUtility.HtmlEncode(hospital?.Name ?? "-")}</b></p>
                  <p>الوقت: <b>{DateTime.UtcNow:yyyy-MM-dd HH:mm}</b> (UTC)</p>
                  <p>السبب المسجّل: {WebUtility.HtmlEncode(reason)}</p>
                  <p>تقدر تراجع كل من تعامل مع ملفك من صفحة "ملفي الطبي" في المنصة.</p>
                </div>
                """;

            await _emailService.SendAsync(
                account.Email, "تنبيه: تم فتح ملفك الطبي بوصول طارئ", body);
        }
        catch (Exception ex)
        {
            // فشل الإيميل ما يمنعش الدكتور من شغله (الـ Audit اتسجّل بالفعل)
            _logger.LogError(ex, "فشل إرسال تنبيه الطوارئ للمريض {NationalId}", patient.NationalId);
        }
    }
    // ===== دالة مساعدة: تسجيل الدخول في الـ AccessLog =====
    private async Task WriteLogAsync(
        Guid patientId, CurrentUser user, AccessType type, string? reason)
    {
        var log = new AccessLog
        {
            PatientId = patientId,
            AccessedByUserId = user.Id,
            HospitalId = user.HospitalId,
            AccessType = type,
            Reason = reason
        };

        await _unitOfWork.AccessLogs.AddAsync(log);
        await _unitOfWork.SaveChangesAsync();
    }
    // ===== 4) المريض يشوف ملفه الكامل =====
    public async Task<ServiceResult<FullProfileDto>> GetMyProfileAsync(CurrentUser patientUser)
    {
        if (patientUser.Role != Roles.Patient)
            return ServiceResult<FullProfileDto>.Fail("للمرضى فقط", ServiceError.Forbidden);

        var user = await _userManager.FindByIdAsync(patientUser.Id);
        if (user is null)
            return ServiceResult<FullProfileDto>.Fail("الحساب غير موجود", ServiceError.NotFound);

        var patient = await _unitOfWork.Patients.FirstOrDefaultAsync(p => p.NationalId == user.NationalId);
        if (patient is null)
            return ServiceResult<FullProfileDto>.Fail("الملف الطبي غير موجود", ServiceError.NotFound);

        var records = await _unitOfWork.MedicalRecords.FindAsync(
            r => r.PatientId == patient.Id,
            r => r.Hospital);

        return ServiceResult<FullProfileDto>.Success(new FullProfileDto
        {
            Summary = _mapper.Map<EmergencySummaryDto>(patient),
            Records = _mapper.Map<List<MedicalRecordDto>>(
                records.OrderByDescending(r => r.CreatedAt))
        });
    }
}