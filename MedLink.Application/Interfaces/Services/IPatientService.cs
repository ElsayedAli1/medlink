using MedLink.Application.Common;
using MedLink.Application.DTOs.Patients;

namespace MedLink.Application.Interfaces.Services;

public interface IPatientService
{
    Task<ServiceResult<PatientDto>> RegisterAsync(RegisterPatientDto dto);
    Task ResendActivationAsync(string nationalId);
}