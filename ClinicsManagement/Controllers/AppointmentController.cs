using ClinicsManagement.DTOs.Appointments;
using ClinicsManagement.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicsManagement.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AppointmentController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("patient/{patientId:int}")]
    public async Task<IActionResult> GetPatientAppointments(int patientId, CancellationToken ct)
    {
        var appointments = await _appointmentService.GetPatientAppointmentsAsync(patientId, ct);
        return Ok(appointments);
    }

    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [HttpPost]
    public async Task<IActionResult> CreateAppointment(CreateAppointmentDto dto, CancellationToken ct)
    {
        await _appointmentService.CreateAppointmentAsync(dto, ct);
        return StatusCode(StatusCodes.Status201Created);
    }

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAppointmentById(int id, CancellationToken ct)
    {
        var appointment = await _appointmentService.GetAppointmentByIdAsync(id, ct);

        if (appointment is null)
            return NotFound();

        return Ok(appointment);
    }

    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAppointment(int id, UpdateAppointmentDto dto, CancellationToken ct)
    {
        await _appointmentService.UpdateAppointmentAsync(id, dto, ct);

        return NoContent();
    }

    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAppointment(int id, CancellationToken ct)
    {
        await _appointmentService.DeleteAppointmentAsync(id, ct);

        return NoContent();
    }
}
