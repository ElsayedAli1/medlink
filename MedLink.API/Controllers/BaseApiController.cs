using System.Security.Claims;
using MedLink.Application.Common;
using MedLink.Application.DTOs.Users;
using Microsoft.AspNetCore.Mvc;

namespace MedLink.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public abstract class BaseApiController : ControllerBase
{
    protected CurrentUser GetCurrentUser() => new()
    {
        Id = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
        Role = User.FindFirstValue(ClaimTypes.Role)!,
        HospitalId = Guid.TryParse(User.FindFirstValue("hospitalId"), out var hid) ? hid : null
    };

    protected ActionResult ToErrorResult<T>(ServiceResult<T> result) => result.ErrorType switch
    {
        ServiceError.Conflict => Conflict(new { message = result.Error }),
        ServiceError.NotFound => NotFound(new { message = result.Error }),
        ServiceError.Forbidden => StatusCode(StatusCodes.Status403Forbidden, new { message = result.Error }),
        ServiceError.TooManyRequests => StatusCode(StatusCodes.Status429TooManyRequests, new { message = result.Error }),
        _ => BadRequest(new { message = result.Error })

    };
}