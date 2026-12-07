using MedLink.Application.Common;
using MedLink.Application.DTOs.Auth;
using MedLink.Application.Interfaces.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;

namespace MedLink.Infrastructure.Identity;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly JwtSettings _jwt;
    private readonly IEmailService _emailService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        IOptions<JwtSettings> jwt,
        IEmailService emailService,
        ILogger<AuthService> logger)
    {
        _userManager = userManager;
        _jwt = jwt.Value;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<ServiceResult<AuthResponse>> LoginAsync(LoginRequest request)
    {
        const string invalid = "الرقم القومي أو كلمة السر غير صحيحة";
        const string locked = "تم قفل الحساب مؤقتاً بسبب محاولات فاشلة كتيرة، حاول بعد 15 دقيقة";

        var user = await _userManager.FindByNameAsync(request.NationalId);

        if (user is null || !user.IsActive)
            return ServiceResult<AuthResponse>.Fail(invalid);

        if (await _userManager.IsLockedOutAsync(user))
            return ServiceResult<AuthResponse>.Fail(locked, ServiceError.TooManyRequests);

        if (!await _userManager.CheckPasswordAsync(user, request.Password))
        {
            await _userManager.AccessFailedAsync(user);

            return await _userManager.IsLockedOutAsync(user)
                ? ServiceResult<AuthResponse>.Fail(locked, ServiceError.TooManyRequests)
                : ServiceResult<AuthResponse>.Fail(invalid);
        }

        await _userManager.ResetAccessFailedCountAsync(user);

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? string.Empty;

        var expiresAt = DateTime.UtcNow.AddMinutes(_jwt.ExpiryMinutes);
        var token = GenerateToken(user, role, expiresAt);

        return ServiceResult<AuthResponse>.Success(new AuthResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            UserId = user.Id,
            FullName = user.FullName,
            Role = role
        });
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
    public async Task ForgotPasswordAsync(string nationalId)
    {
        var user = await _userManager.FindByNameAsync(nationalId);

        // نخرج بصمت: مش موجود، موقوف، غير مفعّل، أو بدون إيميل
        if (user is null || !user.IsActive || !user.EmailConfirmed
            || string.IsNullOrWhiteSpace(user.Email))
            return;

        try
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var body = $"""
                <div dir="rtl" style="font-family:Tahoma,Arial">
                  <h3>إعادة تعيين كلمة السر</h3>
                  <p>أهلاً {WebUtility.HtmlEncode(user.FullName)}،</p>
                  <p>وصلنا طلب لإعادة تعيين كلمة السر لحسابك. استخدم الكود ده في صفحة "نسيت كلمة السر":</p>
                  <p><code>{token}</code></p>
                  <p>لو إنت مش اللي طلبت، تجاهل الرسالة وكلمة سرك هتفضل زي ما هي.</p>
                </div>
                """;

            await _emailService.SendAsync(user.Email, "إعادة تعيين كلمة السر - MedLink", body);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "فشل إرسال كود إعادة تعيين كلمة السر للحساب {NationalId}", nationalId);
        }
    }

    public async Task<ServiceResult<bool>> ResetPasswordAsync(ResetPasswordDto dto)
    {
        const string invalid = "بيانات غير صحيحة أو الكود منتهي";

        var user = await _userManager.FindByNameAsync(dto.NationalId);
        if (user is null || !user.IsActive || !user.EmailConfirmed)
            return ServiceResult<bool>.Fail(invalid);

        var result = await _userManager.ResetPasswordAsync(user, dto.Token, dto.NewPassword);
        if (result.Succeeded)
            return ServiceResult<bool>.Success(true);

        // كود غلط = رسالة موحّدة، وباسورد ضعيف = نقول السبب
        if (result.Errors.Any(e => e.Code == "InvalidToken"))
            return ServiceResult<bool>.Fail(invalid);

        return ServiceResult<bool>.Fail(
            string.Join(" | ", result.Errors.Select(e => e.Description)));
    }

    public async Task<ServiceResult<bool>> ChangePasswordAsync(string userId, ChangePasswordDto dto)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return ServiceResult<bool>.Fail("الحساب غير موجود", ServiceError.NotFound);

        var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
        if (result.Succeeded)
            return ServiceResult<bool>.Success(true);

        if (result.Errors.Any(e => e.Code == "PasswordMismatch"))
            return ServiceResult<bool>.Fail("كلمة السر الحالية غير صحيحة");

        return ServiceResult<bool>.Fail(
            string.Join(" | ", result.Errors.Select(e => e.Description)));
    }
}
