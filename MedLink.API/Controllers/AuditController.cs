using MedLink.Application.Common;
using MedLink.Application.Constants;
using MedLink.Application.DTOs.Dashboard;
using MedLink.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedLink.API.Controllers;

[Authorize(Roles = Roles.HospitalAdmin)]
public class AuditController : BaseApiController
{
    private readonly IAuditService _service;

    public AuditController(IAuditService service)
    {
        _service = service;
    }

    [HttpGet("emergency")]
    [ProducesResponseType(typeof(PagedResult<EmergencyAuditDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<EmergencyAuditDto>>> GetEmergencies(
        [FromQuery] PageRequest paging)
    {
        var result = await _service.GetHospitalEmergenciesAsync(GetCurrentUser(), paging);

        return result.Succeeded ? Ok(result.Data) : ToErrorResult(result);
    }
}