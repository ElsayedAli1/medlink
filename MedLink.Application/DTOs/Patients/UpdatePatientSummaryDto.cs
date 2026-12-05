using System.ComponentModel.DataAnnotations;
using MedLink.Domain.Enums;

namespace MedLink.Application.DTOs.Patients;

public class UpdatePatientSummaryDto
{
    [EnumDataType(typeof(BloodType))]
    public BloodType BloodType { get; set; }

    [MaxLength(1000)]
    public string? ChronicDiseases { get; set; }

    [MaxLength(1000)]
    public string? Allergies { get; set; }

    [MaxLength(1000)]
    public string? CurrentMedications { get; set; }

    [MaxLength(200)]
    public string? EmergencyContactName { get; set; }

    [MaxLength(20)]
    public string? EmergencyContactPhone { get; set; }
}