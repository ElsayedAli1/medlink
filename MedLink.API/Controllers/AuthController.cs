using MedLink.Application.DTOs.Auth;
using MedLink.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace MedLink.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);

        if (result is null)
            return Unauthorized(new { message = "الرقم القومي أو كلمة السر غير صحيحة" });

        return Ok(result);
    }
    [HttpPost("activate")]
    public async Task<IActionResult> Activate(ActivateAccountDto dto)
    {
        var result = await _authService.ActivateAccountAsync(dto);

        if (!result.Succeeded)
            return BadRequest(new { message = result.Error });

        return Ok(new { message = "تم تفعيل الحساب، تقدر تسجّل دخول دلوقتي" });
    }
}