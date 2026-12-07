using System.ComponentModel.DataAnnotations;

namespace MedLink.Application.DTOs.Auth;

public class ForgotPasswordDto
{
    [Required]
    [RegularExpression(@"^\d{14}$", ErrorMessage = "الرقم القومي لازم يكون 14 رقم")]
    public string NationalId { get; set; } = string.Empty;
}