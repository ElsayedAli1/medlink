using MedLink.Application.DTOs.Hospitals;

namespace MedLink.Application.Interfaces.Services;

public interface IHospitalService
{
    Task<IReadOnlyList<HospitalDto>> GetAllAsync();
    Task<HospitalDto?> GetByIdAsync(Guid id);
    Task<HospitalDto> CreateAsync(CreateHospitalDto dto);
    Task<HospitalDto?> UpdateAsync(Guid id, UpdateHospitalDto dto);
    Task<bool> DeleteAsync(Guid id);
}