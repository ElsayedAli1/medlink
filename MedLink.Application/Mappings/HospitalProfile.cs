using AutoMapper;
using MedLink.Application.DTOs.Hospitals;
using MedLink.Domain.Entities;

namespace MedLink.Application.Mappings;

public class HospitalProfile : Profile
{
    public HospitalProfile()
    {
        CreateMap<Hospital, HospitalDto>();
        CreateMap<CreateHospitalDto, Hospital>();
        CreateMap<UpdateHospitalDto, Hospital>();
    }
}