using MedLink.Domain.Enums;

namespace MedLink.Application.DTOs.Patients;

public class PatientDto
{
    public Guid Id { get; set; }
    public string NationalId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public BloodType BloodType { get; set; }
    public string? ChronicDiseases { get; set; }
    public string? Allergies { get; set; }
    public string? CurrentMedications { get; set; }
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactPhone { get; set; }
}