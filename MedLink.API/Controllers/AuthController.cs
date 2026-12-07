using MedLink.Application.Common;
using MedLink.Application.DTOs.Auth;
using MedLink.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace MedLink.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IPatientService _patientService;

    public AuthController(IAuthService authService, IPatientService patientService)
    {
        _authService = authService;
        _patientService = patientService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);

        if (result.Succeeded)
            return Ok(result.Data);

        return result.ErrorType == ServiceError.TooManyRequests
            ? StatusCode(StatusCodes.Status429TooManyRequests, new { message = result.Error })
            : Unauthorized(new { message = result.Error });
    }
    [HttpPost("activate")]
    public async Task<IActionResult> Activate(ActivateAccountDto dto)
    {
        var result = await _authService.ActivateAccountAsync(dto);

        if (!result.Succeeded)
            return BadRequest(new { message = result.Error });

        return Ok(new { message = "تم تفعيل الحساب، تقدر تسجّل دخول دلوقتي" });
    }
    [HttpPost("resend-activation")]
    public async Task<IActionResult> ResendActivation(ResendActivationDto dto)
    {
        await _patientService.ResendActivationAsync(dto.NationalId);

        // نفس الرد دايماً
        return Ok(new { message = "لو الحساب موجود وغير مفعّل، هيوصلك كود جديد على الإيميل المسجّل" });
    }
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
    {
        await _authService.ForgotPasswordAsync(dto.NationalId);

        // نفس الرد دايماً
        return Ok(new { message = "لو الحساب موجود ومفعّل، هيوصلك كود على الإيميل المسجّل" });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
    {
        var result = await _authService.ResetPasswordAsync(dto);

        return result.Succeeded
            ? Ok(new { message = "تم تغيير كلمة السر، سجّل دخولك الآن" })
            : BadRequest(new { message = result.Error });
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var result = await _authService.ChangePasswordAsync(userId, dto);

        return result.Succeeded
            ? Ok(new { message = "تم تغيير كلمة السر" })
            : BadRequest(new { message = result.Error });
    }
}