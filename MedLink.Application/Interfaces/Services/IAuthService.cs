using MedLink.Application.Common;
using MedLink.Application.DTOs.Auth;

namespace MedLink.Application.Interfaces.Services;

public interface IAuthService
{
    Task<AuthResponse?> LoginAsync(LoginRequest request);
    Task<ServiceResult<bool>> ActivateAccountAsync(ActivateAccountDto dto);
}