namespace MedLink.Application.DTOs.Users;

public class CurrentUser
{
    public string Id { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public Guid? HospitalId { get; set; }
}