using System.Security.Claims;
using MedLink.Application.Common;
using MedLink.Application.Constants;
using MedLink.Application.DTOs.Users;
using MedLink.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedLink.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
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
        var currentUser = new CurrentUser
        {
            Id = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
            Role = User.FindFirstValue(ClaimTypes.Role)!,
            HospitalId = Guid.TryParse(User.FindFirstValue("hospitalId"), out var hid) ? hid : null
        };

        var result = await _userService.CreateStaffAsync(dto, currentUser);

        if (result.Succeeded)
            return StatusCode(StatusCodes.Status201Created, result.Data);

        return result.ErrorType switch
        {
            ServiceError.Forbidden => StatusCode(StatusCodes.Status403Forbidden, new { message = result.Error }),
            ServiceError.NotFound => NotFound(new { message = result.Error }),
            ServiceError.Conflict => Conflict(new { message = result.Error }),
            _ => BadRequest(new { message = result.Error })
        };
    }
}