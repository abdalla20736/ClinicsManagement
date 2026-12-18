using ClinicsManagement.DTOs.Clinics;
using ClinicsManagement.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicsManagement.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ClinicController : ControllerBase
{
    private readonly IClinicService clinicService;
    public ClinicController(IClinicService clinicService)
    {
        this.clinicService = clinicService;
    }
    // GET: ClinicController
    [HttpGet] // GET: baseUrl/api/Clinic
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAll(CancellationToken ct)
    {
        var clinics = await clinicService.GetAllAsync(ct);
        return Ok(clinics);
    }

    // GET: ClinicController/Details/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClinicDto>> GetById(int id, CancellationToken ct)
    {
        var clinic = await clinicService.GetByIdAsync(id, ct);
        if (clinic == null)
            return NotFound();

        return Ok(clinic);
    }



    // POST: ClinicController/Create
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ClinicDto>> Create(CreateClinicDto dto, CancellationToken ct)
    {
        var clinic = await clinicService.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = clinic.Id }, clinic);
    }


    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> Update(int id, UpdateClinicDto dto, CancellationToken ct)
    {
        var result = await clinicService.UpdateAsync(id, dto, ct);

        return result ? NoContent() : NotFound();
    }
    
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await clinicService.DeleteAsync(id, ct);

        return result ? NoContent() : NotFound();
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> ChangeStatus(int id, UpdateClinicStatusDto dto, CancellationToken ct)
    {
        var result = await clinicService.ChangeStatusAsync(id, dto, ct);

        return result ? NoContent() : NotFound();
    }
}
