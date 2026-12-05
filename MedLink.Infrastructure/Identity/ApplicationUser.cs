using Microsoft.AspNetCore.Identity;

namespace MedLink.Infrastructure.Identity;

public class ApplicationUser :IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;
    public Guid? HospitalId { get; set; }
    public bool IsActive { get; set; } = true;
}