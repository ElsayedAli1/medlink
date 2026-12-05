using System.ComponentModel.DataAnnotations;

namespace MedLink.Application.DTOs.Users;

public class CreateStaffDto
{
    [Required, StringLength(14, MinimumLength = 14)]
    [RegularExpression(@"^\d{14}$", ErrorMessage = "الرقم القومي لازم يكون 14 رقم")]
    public string NationalId { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(8)]
    public string Password { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = string.Empty;

    // بيستخدمه Admin فقط لما يعمل HospitalAdmin
    public Guid? HospitalId { get; set; }
}