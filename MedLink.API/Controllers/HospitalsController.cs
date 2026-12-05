using MedLink.Application.Constants;
using MedLink.Application.DTOs.Hospitals;
using MedLink.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedLink.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class HospitalsController : ControllerBase
{
    private readonly IHospitalService _hospitalService;

    public HospitalsController(IHospitalService hospitalService)
    {
        _hospitalService = hospitalService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<HospitalDto>>> GetAll()
        => Ok(await _hospitalService.GetAllAsync());

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<HospitalDto>> GetById(Guid id)
    {
        var hospital = await _hospitalService.GetByIdAsync(id);
        return hospital is null ? NotFound() : Ok(hospital);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<HospitalDto>> Create(CreateHospitalDto dto)
    {
        var created = await _hospitalService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<HospitalDto>> Update(Guid id, UpdateHospitalDto dto)
    {
        var updated = await _hospitalService.UpdateAsync(id, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _hospitalService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}