using System.ComponentModel.DataAnnotations;

namespace MedLink.Application.DTOs.Hospitals;

public class CreateHospitalDto
{
    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string City { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Phone { get; set; }
}