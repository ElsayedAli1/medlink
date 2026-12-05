using System.ComponentModel.DataAnnotations;
using MedLink.Domain.Enums;

namespace MedLink.Application.DTOs.Patients;

public class CreateMedicalRecordDto
{
    [Required, EnumDataType(typeof(RecordType))]
    public RecordType Type { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Notes { get; set; }
}