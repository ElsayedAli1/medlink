using System.Net;
using AutoMapper;
using MedLink.Application.Common;
using MedLink.Application.Constants;
using MedLink.Application.DTOs.Patients;
using MedLink.Application.Interfaces.Repositories;
using MedLink.Application.Interfaces.Services;
using MedLink.Domain.Entities;
//using MedLink.Application.Interfaces.Services.IPatientService;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace MedLink.Infrastructure.Identity;

public class PatientService : IPatientService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IEmailService _emailService;
    private readonly ILogger<PatientService> _logger;

    public PatientService(
        UserManager<ApplicationUser> userManager,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IEmailService emailService,
        ILogger<PatientService> logger)
    {
        _userManager = userManager;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<ServiceResult<PatientDto>> RegisterAsync(RegisterPatientDto dto)
    {
        // 1) فحص التكرار
        if (await _unitOfWork.Patients.FirstOrDefaultAsync(p => p.NationalId == dto.NationalId) is not null
            || await _userManager.FindByNameAsync(dto.NationalId) is not null)
            return ServiceResult<PatientDto>.Fail("المريض مسجّل بالفعل بهذا الرقم القومي", ServiceError.Conflict);

        if (await _userManager.FindByEmailAsync(dto.Email) is not null)
            return ServiceResult<PatientDto>.Fail("الإيميل مسجّل بالفعل", ServiceError.Conflict);

        // 2) حساب الدخول (من غير باسورد، المريض هيختاره عند التفعيل)
        var user = new ApplicationUser
        {
            UserName = dto.NationalId,
            Email = dto.Email,
            FullName = dto.FullName,
            NationalId = dto.NationalId,
            EmailConfirmed = false,
            IsActive = true
        };

        var createResult = await _userManager.CreateAsync(user);
        if (!createResult.Succeeded)
            return ServiceResult<PatientDto>.Fail(
                string.Join(" | ", createResult.Errors.Select(e => e.Description)));

        await _userManager.AddToRoleAsync(user, Roles.Patient);

        // 3) الملف الطبي (لو فشل نمسح الحساب عشان ما يبقاش في حساب من غير ملف)
        var patient = _mapper.Map<Patient>(dto);
        try
        {
            await _unitOfWork.Patients.AddAsync(patient);
            await _unitOfWork.SaveChangesAsync();
        }
        catch
        {
            await _userManager.DeleteAsync(user);
            throw;
        }

        // 4) إيميل التفعيل (فشله ما يلغيش التسجيل)
        try
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            await _emailService.SendAsync(dto.Email, "فعّل حسابك في MedLink", BuildEmail(dto.FullName, dto.NationalId, token));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "فشل إرسال إيميل التفعيل للمريض {NationalId}", dto.NationalId);
        }

        return ServiceResult<PatientDto>.Success(_mapper.Map<PatientDto>(patient));
    }
    public async Task ResendActivationAsync(string nationalId)
    {
        var user = await _userManager.FindByNameAsync(nationalId);

        // نخرج بصمت لو مش موجود أو اتفعّل أو موقوف (ما نكشفش حاجة)
        if (user is null || user.EmailConfirmed || !user.IsActive || string.IsNullOrEmpty(user.Email))
            return;

        // نتأكد إنه حساب مريض مش موظف
        if (!await _userManager.IsInRoleAsync(user, Roles.Patient))
            return;

        try
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            await _emailService.SendAsync(
                user.Email,
                "كود تفعيل جديد لحسابك في MedLink",
                BuildEmail(user.FullName, user.NationalId, token));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "فشل إعادة إرسال كود التفعيل للمريض {NationalId}", nationalId);
        }
    }

    private static string BuildEmail(string fullName, string nationalId, string token) => $"""
        <div dir="rtl" style="font-family:Tahoma,Arial">
          <h3>أهلاً {WebUtility.HtmlEncode(fullName)}</h3>
          <p>تم إنشاء ملفك الطبي على منصة MedLink.</p>
          <p>لتفعيل حسابك واختيار كلمة السر، استخدم البيانات دي:</p>
          <p>الرقم القومي: <b>{nationalId}</b></p>
          <p>كود التفعيل:</p>
          <p><code>{token}</code></p>
        </div>
        """;

    
}