namespace MedLink.Application.DTOs.Dashboard;

public class EmergencyAuditDto
{
    public DateTime At { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string? Reason { get; set; }
}