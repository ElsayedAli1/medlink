using MedLink.Application.Constants;
using MedLink.Application.DTOs.Users;
using MedLink.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedLink.API.Controllers;

[Authorize]
public class UsersController : BaseApiController
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("staff")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.HospitalAdmin}")]
    public async Task<ActionResult<UserDto>> CreateStaff(CreateStaffDto dto)
    {
        var result = await _userService.CreateStaffAsync(dto, GetCurrentUser());

        return result.Succeeded
            ? StatusCode(StatusCodes.Status201Created, result.Data)
            : ToErrorResult(result);
    }
}