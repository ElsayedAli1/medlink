using MedLink.Domain.Enums;

namespace MedLink.Application.DTOs.Patients;

public class MedicalRecordDto
{
    public Guid Id { get; set; }
    public RecordType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public bool HasFile { get; set; }
    public Guid HospitalId { get; set; }
    public string HospitalName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}