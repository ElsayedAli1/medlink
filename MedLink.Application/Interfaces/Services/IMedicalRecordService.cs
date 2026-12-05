using MedLink.Application.Common;
using MedLink.Application.DTOs.Patients;
using MedLink.Application.DTOs.Users;

namespace MedLink.Application.Interfaces.Services;

public interface IMedicalRecordService
{
    Task<ServiceResult<MedicalRecordDto>> AddRecordAsync(
        string nationalId, CreateMedicalRecordDto dto, CurrentUser doctor);

    Task<ServiceResult<EmergencySummaryDto>> UpdateSummaryAsync(
        string nationalId, UpdatePatientSummaryDto dto, CurrentUser doctor);
    Task<ServiceResult<MedicalRecordDto>> UploadFileAsync(
        Guid recordId, Stream content, string fileName, long length, CurrentUser doctor);

    Task<ServiceResult<FileDownloadDto>> DownloadFileAsync(
        Guid recordId, CurrentUser doctor);
    Task<ServiceResult<FileDownloadDto>> DownloadMyFileAsync(
    Guid recordId, CurrentUser patientUser);
}