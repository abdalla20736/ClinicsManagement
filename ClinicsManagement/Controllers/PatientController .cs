using ClinicsManagement.DTOs.Clinics;
using ClinicsManagement.DTOs.Patients;
using ClinicsManagement.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicsManagement.Controllers;

[Route("api/[controller]")]
[ApiController]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
public class PatientController : ControllerBase
{
    private readonly IPatientService _patientService;
    public PatientController(IPatientService patientService)
    {
        _patientService = patientService;
    }
    // GET: ClinicController
    [HttpGet] // GET: baseUrl/api/Clinic
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PatientDto>>> GetAll(CancellationToken ct)
    {
        var patients = await _patientService.GetAllAsync(ct);
        return Ok(patients);
    }

    // GET: ClinicController/Details/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClinicDto>> GetById(int id, CancellationToken ct)
    {
        var patient = await _patientService.GetByIdAsync(id, ct);
        if (patient == null)
            return NotFound();

        return Ok(patient);
    }



    // POST: ClinicController/Create
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PatientDto>> Create(CreatePatientDto dto, CancellationToken ct)
    {
        var patient = await _patientService.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);
    }


    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Update(int id, UpdatePatientDto dto, CancellationToken ct)
    {
        var result = await _patientService.UpdateAsync(id, dto, ct);

        return result ? NoContent() : NotFound();
    }
    
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await _patientService.DeleteAsync(id, ct);

        return result ? NoContent() : NotFound();
    }

   
}
