using AutoMapper;
using MedLink.Application.DTOs.Patients;
using MedLink.Domain.Entities;

namespace MedLink.Application.Mappings;

public class PatientProfile : Profile
{
    public PatientProfile()
    {
        CreateMap<Patient, PatientDto>();
        CreateMap<RegisterPatientDto, Patient>();

        CreateMap<Patient, EmergencySummaryDto>()
            .ForMember(d => d.PatientId, o => o.MapFrom(s => s.Id));

        CreateMap<MedicalRecord, MedicalRecordDto>()
    .ForMember(d => d.HasFile, o => o.MapFrom(s => s.FilePath != null));
        CreateMap<CreateMedicalRecordDto, MedicalRecord>();
        CreateMap<UpdatePatientSummaryDto, Patient>();
    }
}