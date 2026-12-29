using ClinicsManagement.DTOs.Appointments;
using ClinicsManagement.DTOs.Clinics;

namespace ClinicsManagement.Services.Interfaces;

public interface IAppointmentService
{
    Task<IEnumerable<AppointmentDto>> GetPatientAppointmentsAsync(int patientId, CancellationToken ct = default);
    Task CreateAppointmentAsync(CreateAppointmentDto dto, CancellationToken ct = default);
    Task<AppointmentDto?> GetAppointmentByIdAsync(int id, CancellationToken ct = default);
    Task UpdateAppointmentAsync(int id, UpdateAppointmentDto dto, CancellationToken ct = default);
    Task DeleteAppointmentAsync(int id, CancellationToken ct = default);
}
