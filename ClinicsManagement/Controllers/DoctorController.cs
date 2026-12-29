using ClinicsManagement.DTOs.Doctors;
using ClinicsManagement.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicsManagement.Controllers;

[Route("api/[controller]")]
[ApiController]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
public class DoctorController : ControllerBase
{
    private readonly IDoctorService _doctorService;
    public DoctorController(IDoctorService doctorService)
    {
        _doctorService = doctorService;
    }
    // GET: ClinicController
    [HttpGet] // GET: baseUrl/api/GetAll
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll(CancellationToken ct)
    {
        var doctors = await _doctorService.GetAllAsync(ct);
        return Ok(doctors);
    }

    // GET: ClinicController/GetById/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DoctorDto>> GetById(int id, CancellationToken ct)
    {
        var doctor = await _doctorService.GetByIdAsync(id, ct);
        if (doctor == null)
            return NotFound();

        return Ok(doctor);
    }



    // POST: ClinicController/Create
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DoctorDto>> Create(CreateDoctorDto dto, CancellationToken ct)
    {
        var doctor = await _doctorService.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = doctor.Id }, doctor);
    }


    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> Update(int id, UpdateDoctorDto dto, CancellationToken ct)
    {
        var result = await _doctorService.UpdateAsync(id, dto, ct);

        return result ? NoContent() : NotFound();
    }
    
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await _doctorService.DeleteAsync(id, ct);

        return result ? NoContent() : NotFound();
    }

   
}
