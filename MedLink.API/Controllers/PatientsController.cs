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
public class PatientsController : ControllerBase
{
    private readonly IPatientService _patientService;
    private readonly IPatientAccessService _accessService;
    private readonly IMedicalRecordService _recordService;

    public PatientsController(
        IPatientService patientService,
        IPatientAccessService accessService,
        IMedicalRecordService recordService)
    {
        _patientService = patientService;
        _accessService = accessService;
        _recordService = recordService;
    }

    // ===== تسجيل مريض =====
    [HttpPost("register")]
    [Authorize(Roles = $"{Roles.Doctor},{Roles.HospitalAdmin},{Roles.Receptionist}")]
    public async Task<ActionResult<PatientDto>> Register(RegisterPatientDto dto)
    {
        var result = await _patientService.RegisterAsync(dto);

        if (result.Succeeded)
            return StatusCode(StatusCodes.Status201Created, result.Data);

        return ToErrorResult(result);
    }

    // ===== ملخص الطوارئ (وصول عادي) =====
    [HttpGet("{nationalId}/summary")]
    [Authorize(Roles = Roles.Doctor)]
    public async Task<ActionResult<EmergencySummaryDto>> GetSummary(string nationalId)
    {
        var result = await _accessService.GetEmergencySummaryAsync(nationalId, GetCurrentUser());

        return result.Succeeded ? Ok(result.Data) : ToErrorResult(result);
    }

    // ===== الملف الكامل (وصول طارئ) =====
    [HttpPost("{nationalId}/emergency-access")]
    [Authorize(Roles = Roles.Doctor)]
    public async Task<ActionResult<FullProfileDto>> EmergencyAccess(
        string nationalId, EmergencyAccessRequest request)
    {
        var result = await _accessService.GetFullProfileAsync(
            nationalId, request.Reason, GetCurrentUser());

        return result.Succeeded ? Ok(result.Data) : ToErrorResult(result);
    }

    // ===== المريض يشوف مين فتح ملفه =====
    [HttpGet("me/access-log")]
    [Authorize(Roles = Roles.Patient)]
    public async Task<ActionResult<IReadOnlyList<AccessLogDto>>> GetMyAccessLog()
    {
        var result = await _accessService.GetMyAccessLogAsync(GetCurrentUser());

        return result.Succeeded ? Ok(result.Data) : ToErrorResult(result);
    }
    // ===== إضافة سجل طبي =====
    [HttpPost("{nationalId}/records")]
    [Authorize(Roles = $"{Roles.Doctor},{Roles.Lab}")]
    public async Task<ActionResult<MedicalRecordDto>> AddRecord(
        string nationalId, CreateMedicalRecordDto dto)
    {
        var result = await _recordService.AddRecordAsync(nationalId, dto, GetCurrentUser());

        return result.Succeeded
            ? StatusCode(StatusCodes.Status201Created, result.Data)
            : ToErrorResult(result);
    }

    // ===== تحديث ملخص الطوارئ =====
    [HttpPut("{nationalId}/summary")]
    [Authorize(Roles = Roles.Doctor)]
    public async Task<ActionResult<EmergencySummaryDto>> UpdateSummary(
        string nationalId, UpdatePatientSummaryDto dto)
    {
        var result = await _recordService.UpdateSummaryAsync(nationalId, dto, GetCurrentUser());

        return result.Succeeded ? Ok(result.Data) : ToErrorResult(result);
    }
    // ===== المريض يشوف ملفه الكامل =====
    [HttpGet("me")]
    [Authorize(Roles = Roles.Patient)]
    public async Task<ActionResult<FullProfileDto>> GetMyProfile()
    {
        var result = await _accessService.GetMyProfileAsync(GetCurrentUser());

        return result.Succeeded ? Ok(result.Data) : ToErrorResult(result);
    }

    // ===== المريض يحمّل ملف من سجلاته =====
    [HttpGet("me/records/{recordId:guid}/file")]
    [Authorize(Roles = Roles.Patient)]
    public async Task<IActionResult> DownloadMyFile(Guid recordId)
    {
        var result = await _recordService.DownloadMyFileAsync(recordId, GetCurrentUser());

        if (!result.Succeeded)
            return ToErrorResult(result);

        return File(result.Data!.Content, result.Data.ContentType, result.Data.FileName);
    }
    // ===== دوال مساعدة =====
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