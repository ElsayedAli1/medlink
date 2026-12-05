namespace MedLink.Application.DTOs.Hospitals;

public class HospitalDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string? Phone { get; set; }
}