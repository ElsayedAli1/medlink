namespace MedLink.Application.DTOs.Auth;

public class LoginRequest
{
    public string NationalId { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}