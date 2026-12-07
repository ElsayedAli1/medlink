using MedLink.Application.Common;
using MedLink.Application.DTOs.Auth;

namespace MedLink.Application.Interfaces.Services;

public interface IAuthService
{
    Task<ServiceResult<AuthResponse>> LoginAsync(LoginRequest request);

    Task<ServiceResult<bool>> ActivateAccountAsync(ActivateAccountDto dto);
    Task ForgotPasswordAsync(string nationalId);
    Task<ServiceResult<bool>> ResetPasswordAsync(ResetPasswordDto dto);
    Task<ServiceResult<bool>> ChangePasswordAsync(string userId, ChangePasswordDto dto);

}