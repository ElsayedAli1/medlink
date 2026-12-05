using MedLink.Application.Common;
using MedLink.Application.DTOs.Patients;
using MedLink.Application.DTOs.Users;

namespace MedLink.Application.Interfaces.Services;

public interface IPatientAccessService
{
    Task<ServiceResult<EmergencySummaryDto>> GetEmergencySummaryAsync(
        string nationalId, CurrentUser doctor);

    Task<ServiceResult<FullProfileDto>> GetFullProfileAsync(
        string nationalId, string reason, CurrentUser doctor);

    Task<ServiceResult<PagedResult<AccessLogDto>>> GetMyAccessLogAsync(
       CurrentUser patient, PageRequest paging);
    Task<ServiceResult<FullProfileDto>> GetMyProfileAsync(CurrentUser patientUser);
}