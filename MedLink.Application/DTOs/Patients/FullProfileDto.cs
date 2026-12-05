namespace MedLink.Application.DTOs.Patients;

public class FullProfileDto
{
    public EmergencySummaryDto Summary { get; set; } = new();
    public IReadOnlyList<MedicalRecordDto> Records { get; set; } = [];
}