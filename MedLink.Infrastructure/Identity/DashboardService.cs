using MedLink.Application.Common;
using MedLink.Application.Constants;
using MedLink.Application.DTOs.Dashboard;
using MedLink.Application.DTOs.Users;
using MedLink.Application.Interfaces.Repositories;
using MedLink.Application.Interfaces.Services;
using MedLink.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MedLink.Infrastructure.Identity;

public class DashboardService : IDashboardService
{
    private const int RecentCount = 5;

    private readonly IUnitOfWork _uow;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardService(IUnitOfWork uow, UserManager<ApplicationUser> userManager)
    {
        _uow = uow;
        _userManager = userManager;
    }

    public async Task<ServiceResult<DashboardDto>> GetAsync(CurrentUser user)
    {
        DashboardDto? dto = user.Role switch
        {
            Roles.Admin => await AdminAsync(),
            Roles.HospitalAdmin => await HospitalAdminAsync(user),
            Roles.Doctor => await DoctorAsync(user),
            Roles.Lab => await LabAsync(user),
            Roles.Patient => await PatientAsync(user),
            Roles.Receptionist => new DashboardDto(),
            _ => null
        };

        if (dto is null)
            return ServiceResult<DashboardDto>.Fail("دور غير معروف", ServiceError.Forbidden);

        dto.Role = user.Role;
        return ServiceResult<DashboardDto>.Success(dto);
    }

    // ===== Admin =====
    private async Task<DashboardDto> AdminAsync()
    {
        var week = DateTime.UtcNow.AddDays(-7);

        var hospitals = await _uow.Hospitals.CountAsync();
        var patients = await _uow.Patients.CountAsync();
        var emergencies = await _uow.AccessLogs.CountAsync(
            a => a.AccessType == AccessType.Emergency && a.CreatedAt >= week);

        var (logs, _) = await _uow.AccessLogs.FindPagedAsync(
            a => a.AccessType == AccessType.Emergency,
            1, RecentCount, a => a.CreatedAt, true, a => a.Hospital!);

        var names = await NamesAsync(logs.Select(l => l.AccessedByUserId));

        return new DashboardDto
        {
            Stats =
            [
                Stat("hospitals", "المستشفيات", hospitals),
                Stat("patients", "المرضى المسجّلين", patients),
                Stat("emergencies", "دخول طارئ (آخر 7 أيام)", emergencies, "danger"),
            ],
            RecentTitle = "آخر حالات الدخول الطارئ",
            Recent = logs.Select(l => new ActivityDto
            {
                At = l.CreatedAt,
                Title = "دخول طارئ بواسطة " + Name(names, l.AccessedByUserId),
                Subtitle = l.Hospital?.Name,
                IsEmergency = true
            }).ToList()
        };
    }

    // ===== HospitalAdmin =====
    private async Task<DashboardDto?> HospitalAdminAsync(CurrentUser user)
    {
        if (user.HospitalId is not Guid hid)
            return new DashboardDto();

        var now = DateTime.UtcNow;
        var week = now.AddDays(-7);
        var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        var records = await _uow.MedicalRecords.CountAsync(
            r => r.HospitalId == hid && r.CreatedAt >= monthStart);
        var emergencies = await _uow.AccessLogs.CountAsync(
            a => a.HospitalId == hid && a.AccessType == AccessType.Emergency && a.CreatedAt >= week);

        var (logs, _) = await _uow.AccessLogs.FindPagedAsync(
            a => a.HospitalId == hid && a.AccessType == AccessType.Emergency,
            1, RecentCount, a => a.CreatedAt, true);

        var names = await NamesAsync(logs.Select(l => l.AccessedByUserId));

        return new DashboardDto
        {
            Stats =
            [
                Stat("records", "سجلات هذا الشهر", records),
                Stat("emergencies", "دخول طارئ لأطبائك (7 أيام)", emergencies, "danger"),
            ],
            RecentTitle = "آخر دخول طارئ من أطباء مستشفاك",
            Recent = logs.Select(l => new ActivityDto
            {
                At = l.CreatedAt,
                Title = Name(names, l.AccessedByUserId),
                Subtitle = l.Reason,
                IsEmergency = true
            }).ToList()
        };
    }

    // ===== Doctor =====
    private async Task<DashboardDto> DoctorAsync(CurrentUser user)
    {
        var records = await _uow.MedicalRecords.CountAsync(r => r.AddedByUserId == user.Id);
        var emergencies = await _uow.AccessLogs.CountAsync(
            a => a.AccessedByUserId == user.Id && a.AccessType == AccessType.Emergency);

        var (mine, _) = await _uow.MedicalRecords.FindPagedAsync(
            r => r.AddedByUserId == user.Id,
            1, RecentCount, r => r.CreatedAt, true, r => r.Hospital);

        return new DashboardDto
        {
            Stats =
            [
                Stat("records", "سجلات أضفتها", records),
                Stat("emergencies", "مرات الدخول الطارئ", emergencies, "danger"),
            ],
            RecentTitle = "آخر سجلاتك",
            Recent = mine.Select(r => new ActivityDto
            {
                At = r.CreatedAt,
                Title = r.Title,
                Subtitle = r.Hospital.Name
            }).ToList()
        };
    }

    // ===== Lab =====
    private async Task<DashboardDto> LabAsync(CurrentUser user)
    {
        var now = DateTime.UtcNow;
        var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        var total = await _uow.MedicalRecords.CountAsync(r => r.AddedByUserId == user.Id);
        var month = await _uow.MedicalRecords.CountAsync(
            r => r.AddedByUserId == user.Id && r.CreatedAt >= monthStart);

        var (mine, _) = await _uow.MedicalRecords.FindPagedAsync(
            r => r.AddedByUserId == user.Id,
            1, RecentCount, r => r.CreatedAt, true, r => r.Hospital);

        return new DashboardDto
        {
            Stats =
            [
                Stat("total", "كل النتائج اللي رفعتها", total),
                Stat("month", "نتائج هذا الشهر", month),
            ],
            RecentTitle = "آخر نتائجك",
            Recent = mine.Select(r => new ActivityDto
            {
                At = r.CreatedAt,
                Title = r.Title,
                Subtitle = r.FilePath is null ? "بدون ملف" : "مع ملف"
            }).ToList()
        };
    }

    // ===== Patient =====
    private async Task<DashboardDto?> PatientAsync(CurrentUser user)
    {
        var account = await _userManager.FindByIdAsync(user.Id);
        if (account is null) return null;

        var patient = await _uow.Patients.FirstOrDefaultAsync(p => p.NationalId == account.NationalId);
        if (patient is null) return null;

        var week = DateTime.UtcNow.AddDays(-7);

        var records = await _uow.MedicalRecords.CountAsync(r => r.PatientId == patient.Id);
        var accesses = await _uow.AccessLogs.CountAsync(a => a.PatientId == patient.Id);
        var emergencies = await _uow.AccessLogs.CountAsync(
            a => a.PatientId == patient.Id && a.AccessType == AccessType.Emergency);
        var recentEmergencies = await _uow.AccessLogs.CountAsync(
            a => a.PatientId == patient.Id && a.AccessType == AccessType.Emergency && a.CreatedAt >= week);

        var (logs, _) = await _uow.AccessLogs.FindPagedAsync(
            a => a.PatientId == patient.Id,
            1, RecentCount, a => a.CreatedAt, true, a => a.Hospital!);

        var names = await NamesAsync(logs.Select(l => l.AccessedByUserId));

        return new DashboardDto
        {
            Stats =
            [
                Stat("records", "سجلاتي الطبية", records),
                Stat("accesses", "مرات التعامل مع ملفي", accesses),
                Stat("emergencies", "دخول طارئ", emergencies, "danger"),
            ],
            RecentTitle = "آخر من تعامل مع ملفي",
            Recent = logs.Select(l => new ActivityDto
            {
                At = l.CreatedAt,
                Title = Name(names, l.AccessedByUserId),
                Subtitle = l.Reason ?? l.Hospital?.Name,
                IsEmergency = l.AccessType == AccessType.Emergency
            }).ToList(),
            Alert = recentEmergencies > 0
                ? "تم فتح ملفك بوصول طارئ خلال آخر 7 أيام. راجع التفاصيل في صفحة ملفي الطبي."
                : null
        };
    }

    // ===== مساعدات =====
    private static StatDto Stat(string key, string label, int value, string tone = "default")
        => new() { Key = key, Label = label, Value = value, Tone = tone };

    private async Task<Dictionary<string, string>> NamesAsync(IEnumerable<string> ids)
    {
        var list = ids.Distinct().ToList();
        return await _userManager.Users
            .Where(u => list.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName);
    }

    private static string Name(Dictionary<string, string> names, string id)
        => names.GetValueOrDefault(id, "غير معروف");
}