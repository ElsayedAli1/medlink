using System.ComponentModel.DataAnnotations;
using MedLink.Domain.Enums;

namespace MedLink.Application.DTOs.Patients;

public class RegisterPatientDto
{
    [Required]
    [RegularExpression(@"^\d{14}$", ErrorMessage = "الرقم القومي لازم يكون 14 رقم")]
    public string NationalId { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public DateOnly DateOfBirth { get; set; }

    public BloodType BloodType { get; set; } = BloodType.Unknown;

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