using MedLink.Application.Common;
using MedLink.Application.DTOs.Auth;
using MedLink.Application.Interfaces.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MedLink.Infrastructure.Identity;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly JwtSettings _jwt;

    public AuthService(UserManager<ApplicationUser> userManager, IOptions<JwtSettings> jwt)
    {
        _userManager = userManager;
        _jwt = jwt.Value;
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByNameAsync(request.NationalId);

        if (user is null || !user.IsActive)
            return null;

        var passwordValid = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!passwordValid)
            return null;

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? string.Empty;

        var expiresAt = DateTime.UtcNow.AddMinutes(_jwt.ExpiryMinutes);
        var token = GenerateToken(user, role, expiresAt);

        return new AuthResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            UserId = user.Id,
            FullName = user.FullName,
            Role = role
        };
    }

    private string GenerateToken(ApplicationUser user, string role, DateTime expiresAt)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.FullName),
            new("nationalId", user.NationalId),
            new(ClaimTypes.Role, role)
        };

        if (user.HospitalId.HasValue)
            claims.Add(new Claim("hospitalId", user.HospitalId.Value.ToString()));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    public async Task<ServiceResult<bool>> ActivateAccountAsync(ActivateAccountDto dto)
    {
        var user = await _userManager.FindByNameAsync(dto.NationalId);

        // رسالة واحدة لكل الحالات عشان ما نكشفش مين مسجّل
        const string invalid = "بيانات التفعيل غير صحيحة أو منتهية";

        if (user is null || !user.IsActive || user.EmailConfirmed)
            return ServiceResult<bool>.Fail(invalid);

        var result = await _userManager.ResetPasswordAsync(user, dto.Token, dto.NewPassword);
        if (!result.Succeeded)
            return ServiceResult<bool>.Fail(
                string.Join(" | ", result.Errors.Select(e => e.Description)));

        user.EmailConfirmed = true;
        await _userManager.UpdateAsync(user);

        return ServiceResult<bool>.Success(true);
    }
}
