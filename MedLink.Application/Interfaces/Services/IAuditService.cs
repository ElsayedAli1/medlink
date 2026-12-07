using MedLink.Application.Common;
using MedLink.Application.DTOs.Dashboard;
using MedLink.Application.DTOs.Users;

namespace MedLink.Application.Interfaces.Services;

public interface IAuditService
{
    Task<ServiceResult<PagedResult<EmergencyAuditDto>>> GetHospitalEmergenciesAsync(
        CurrentUser user, PageRequest paging);
}