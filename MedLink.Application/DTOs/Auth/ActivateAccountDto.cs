using System.ComponentModel.DataAnnotations;

namespace MedLink.Application.DTOs.Auth;

public class ActivateAccountDto
{
    [Required]
    [RegularExpression(@"^\d{14}$", ErrorMessage = "الرقم القومي لازم يكون 14 رقم")]
    public string NationalId { get; set; } = string.Empty;

    [Required]
    public string Token { get; set; } = string.Empty;

    [Required, MinLength(8)]
    public string NewPassword { get; set; } = string.Empty;
}