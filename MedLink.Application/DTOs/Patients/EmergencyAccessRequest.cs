using System.ComponentModel.DataAnnotations;

namespace MedLink.Application.DTOs.Patients;

public class EmergencyAccessRequest
{
    [Required, MinLength(10, ErrorMessage = "اكتب سبب الطوارئ (10 حروف على الأقل)")]
    [MaxLength(500)]
    public string Reason { get; set; } = string.Empty;
}