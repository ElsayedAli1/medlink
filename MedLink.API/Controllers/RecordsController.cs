using System.Security.Claims;
using MedLink.Application.Common;
using MedLink.Application.Constants;
using MedLink.Application.DTOs.Patients;
using MedLink.Application.DTOs.Users;
using MedLink.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedLink.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RecordsController : ControllerBase
{
    private readonly IMedicalRecordService _recordService;

    public RecordsController(IMedicalRecordService recordService)
    {
        _recordService = recordService;
    }

    [HttpPost("{recordId:guid}/file")]
    [Authorize(Roles = $"{Roles.Doctor},{Roles.Lab}")]
    [RequestSizeLimit(11 * 1024 * 1024)]
    public async Task<ActionResult<MedicalRecordDto>> Upload(Guid recordId, IFormFile file)
    {
        await using var stream = file.OpenReadStream();

        var result = await _recordService.UploadFileAsync(
            recordId, stream, file.FileName, file.Length, GetCurrentUser());

        return result.Succeeded ? Ok(result.Data) : ToErrorResult(result);
    }

    [HttpGet("{recordId:guid}/file")]
    [Authorize(Roles = Roles.Doctor)]
    public async Task<IActionResult> Download(Guid recordId)
    {
        var result = await _recordService.DownloadFileAsync(recordId, GetCurrentUser());

        if (!result.Succeeded)
            return ToErrorResult(result);

        return File(result.Data!.Content, result.Data.ContentType, result.Data.FileName);
    }

    private CurrentUser GetCurrentUser() => new()
    {
        Id = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
        Role = User.FindFirstValue(ClaimTypes.Role)!,
        HospitalId = Guid.TryParse(User.FindFirstValue("hospitalId"), out var hid) ? hid : null
    };

    private ActionResult ToErrorResult<T>(ServiceResult<T> result) => result.ErrorType switch
    {
        ServiceError.Conflict => Conflict(new { message = result.Error }),
        ServiceError.NotFound => NotFound(new { message = result.Error }),
        ServiceError.Forbidden => StatusCode(StatusCodes.Status403Forbidden, new { message = result.Error }),
        _ => BadRequest(new { message = result.Error })
    };
}