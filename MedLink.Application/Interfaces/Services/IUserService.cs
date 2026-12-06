using MedLink.Application.Common;
using MedLink.Application.DTOs.Users;

namespace MedLink.Application.Interfaces.Services;

public interface IUserService
{
    Task<ServiceResult<UserDto>> CreateStaffAsync(CreateStaffDto dto, CurrentUser currentUser);
    Task<ServiceResult<IReadOnlyList<UserDto>>> GetStaffAsync(CurrentUser currentUser);
    Task<ServiceResult<UserDto>> SetActiveAsync(
    string userId, bool isActive, CurrentUser currentUser);



}