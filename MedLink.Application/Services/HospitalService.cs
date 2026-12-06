using AutoMapper;
using MedLink.Application.Common;
using MedLink.Application.DTOs.Hospitals;
using MedLink.Application.Interfaces.Repositories;
using MedLink.Application.Interfaces.Services;
using MedLink.Domain.Entities;

namespace MedLink.Application.Services;

public class HospitalService : IHospitalService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public HospitalService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<HospitalDto>> GetAllAsync()
    {
        var hospitals = await _unitOfWork.Hospitals.GetAllAsync();
        return _mapper.Map<IReadOnlyList<HospitalDto>>(hospitals);
    }

    public async Task<HospitalDto?> GetByIdAsync(Guid id)
    {
        var hospital = await _unitOfWork.Hospitals.GetByIdAsync(id);
        return hospital is null ? null : _mapper.Map<HospitalDto>(hospital);
    }

    public async Task<HospitalDto> CreateAsync(CreateHospitalDto dto)
    {
        var hospital = _mapper.Map<Hospital>(dto);

        await _unitOfWork.Hospitals.AddAsync(hospital);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<HospitalDto>(hospital);
    }

    public async Task<HospitalDto?> UpdateAsync(Guid id, UpdateHospitalDto dto)
    {
        var hospital = await _unitOfWork.Hospitals.GetByIdAsync(id);
        if (hospital is null)
            return null;

        _mapper.Map(dto, hospital);

        _unitOfWork.Hospitals.Update(hospital);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<HospitalDto>(hospital);
    }

    public async Task<ServiceResult<bool>> DeleteAsync(Guid id)
    {
        var hospital = await _unitOfWork.Hospitals.GetByIdAsync(id);
        if (hospital is null)
            return ServiceResult<bool>.Fail("المستشفى غير موجودة", ServiceError.NotFound);

        var hasRecords = await _unitOfWork.MedicalRecords.CountAsync(r => r.HospitalId == id) > 0;
        var hasLogs = await _unitOfWork.AccessLogs.CountAsync(a => a.HospitalId == id) > 0;

        if (hasRecords || hasLogs)
            return ServiceResult<bool>.Fail(
                "لا يمكن حذف مستشفى مرتبطة بسجلات مرضى. السجلات الطبية لها قيمة قانونية.",
                ServiceError.Conflict);

        _unitOfWork.Hospitals.Delete(hospital);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult<bool>.Success(true);
    }
}