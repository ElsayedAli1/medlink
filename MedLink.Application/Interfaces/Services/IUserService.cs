using MedLink.Application.Common;
using MedLink.Application.DTOs.Users;

namespace MedLink.Application.Interfaces.Services;

public interface IUserService
{
    Task<ServiceResult<UserDto>> CreateStaffAsync(CreateStaffDto dto, CurrentUser currentUser);
}