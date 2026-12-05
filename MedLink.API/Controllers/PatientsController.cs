using MedLink.Application.Common;
using MedLink.Application.Constants;
using MedLink.Application.DTOs.Patients;
using MedLink.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedLink.API.Controllers;

[Authorize]
public class PatientsController : BaseApiController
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
    [ProducesResponseType(typeof(PatientDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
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
    [ProducesResponseType(typeof(EmergencySummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmergencySummaryDto>> GetSummary(string nationalId)
    {
        var result = await _accessService.GetEmergencySummaryAsync(nationalId, GetCurrentUser());

        return result.Succeeded ? Ok(result.Data) : ToErrorResult(result);
    }

    // ===== الملف الكامل (وصول طارئ) =====
    [HttpPost("{nationalId}/emergency-access")]
    [Authorize(Roles = Roles.Doctor)]
    [ProducesResponseType(typeof(FullProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FullProfileDto>> EmergencyAccess(
        string nationalId, EmergencyAccessRequest request)
    {
        var result = await _accessService.GetFullProfileAsync(
            nationalId, request.Reason, GetCurrentUser());

        return result.Succeeded ? Ok(result.Data) : ToErrorResult(result);
    }

    [HttpGet("me/access-log")]
    [Authorize(Roles = Roles.Patient)]
    [ProducesResponseType(typeof(PagedResult<AccessLogDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResult<AccessLogDto>>> GetMyAccessLog(
    [FromQuery] PageRequest paging)
    {
        var result = await _accessService.GetMyAccessLogAsync(GetCurrentUser(), paging);

        return result.Succeeded ? Ok(result.Data) : ToErrorResult(result);
    }

    // ===== إضافة سجل طبي =====
    [HttpPost("{nationalId}/records")]
    [Authorize(Roles = $"{Roles.Doctor},{Roles.Lab}")]
    [ProducesResponseType(typeof(MedicalRecordDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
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
    [ProducesResponseType(typeof(EmergencySummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmergencySummaryDto>> UpdateSummary(
        string nationalId, UpdatePatientSummaryDto dto)
    {
        var result = await _recordService.UpdateSummaryAsync(nationalId, dto, GetCurrentUser());

        return result.Succeeded ? Ok(result.Data) : ToErrorResult(result);
    }

    // ===== المريض يشوف ملفه الكامل =====
    [HttpGet("me")]
    [Authorize(Roles = Roles.Patient)]
    [ProducesResponseType(typeof(FullProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FullProfileDto>> GetMyProfile()
    {
        var result = await _accessService.GetMyProfileAsync(GetCurrentUser());

        return result.Succeeded ? Ok(result.Data) : ToErrorResult(result);
    }

    // ===== المريض يحمّل ملف من سجلاته =====
    [HttpGet("me/records/{recordId:guid}/file")]
    [Authorize(Roles = Roles.Patient)]
    [Produces("application/octet-stream")]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DownloadMyFile(Guid recordId)
    {
        var result = await _recordService.DownloadMyFileAsync(recordId, GetCurrentUser());

        if (!result.Succeeded)
            return ToErrorResult(result);

        return File(result.Data!.Content, result.Data.ContentType, result.Data.FileName);
    }
}