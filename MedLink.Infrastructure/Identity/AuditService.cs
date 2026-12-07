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

public class AuditService : IAuditService
{
    private readonly IUnitOfWork _uow;
    private readonly UserManager<ApplicationUser> _userManager;

    public AuditService(IUnitOfWork uow, UserManager<ApplicationUser> userManager)
    {
        _uow = uow;
        _userManager = userManager;
    }

    public async Task<ServiceResult<PagedResult<EmergencyAuditDto>>> GetHospitalEmergenciesAsync(
        CurrentUser user, PageRequest paging)
    {
        if (user.Role != Roles.HospitalAdmin || user.HospitalId is not Guid hid)
            return ServiceResult<PagedResult<EmergencyAuditDto>>.Fail(
                "لمديري المستشفيات فقط", ServiceError.Forbidden);

        var (logs, total) = await _uow.AccessLogs.FindPagedAsync(
            a => a.HospitalId == hid && a.AccessType == AccessType.Emergency,
            paging.Page,
            paging.PageSize,
            a => a.CreatedAt,
            descending: true,
            a => a.Patient);

        var ids = logs.Select(l => l.AccessedByUserId).Distinct().ToList();
        var names = await _userManager.Users
            .Where(u => ids.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName);

        var items = logs.Select(l => new EmergencyAuditDto
        {
            At = l.CreatedAt,
            DoctorName = names.GetValueOrDefault(l.AccessedByUserId, "غير معروف"),
            PatientName = Mask(l.Patient.FullName),
            Reason = l.Reason
        }).ToList();

        return ServiceResult<PagedResult<EmergencyAuditDto>>.Success(
            new PagedResult<EmergencyAuditDto>
            {
                Items = items,
                Page = paging.Page,
                PageSize = paging.PageSize,
                TotalCount = total
            });
    }

    // "محمد حسن علي" -> "محمد ح."
    private static string Mask(string name)
    {
        var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length switch
        {
            0 => "-",
            1 => parts[0],
            _ => $"{parts[0]} {parts[1][0]}."
        };
    }
}