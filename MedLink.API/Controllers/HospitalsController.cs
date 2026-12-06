using MedLink.Application.Constants;
using MedLink.Application.DTOs.Hospitals;
using MedLink.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedLink.API.Controllers;

[Authorize]
public class HospitalsController : BaseApiController
{
    private readonly IHospitalService _hospitalService;

    public HospitalsController(IHospitalService hospitalService)
    {
        _hospitalService = hospitalService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<HospitalDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<HospitalDto>>> GetAll()
        => Ok(await _hospitalService.GetAllAsync());

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(HospitalDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<HospitalDto>> GetById(Guid id)
    {
        var hospital = await _hospitalService.GetByIdAsync(id);
        return hospital is null ? NotFound() : Ok(hospital);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(HospitalDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<HospitalDto>> Create(CreateHospitalDto dto)
    {
        var created = await _hospitalService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(HospitalDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<HospitalDto>> Update(Guid id, UpdateHospitalDto dto)
    {
        var updated = await _hospitalService.UpdateAsync(id, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _hospitalService.DeleteAsync(id);

        return result.Succeeded ? NoContent() : ToErrorResult(result);
    }
}