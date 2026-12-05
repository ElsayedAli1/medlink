using MedLink.Domain.Enums;

namespace MedLink.Application.DTOs.Patients;

public class AccessLogDto
{
    public DateTime AccessedAt { get; set; }
    public string AccessedByName { get; set; } = string.Empty;
    public string? HospitalName { get; set; }
    public AccessType AccessType { get; set; }
    public string? Reason { get; set; }
}