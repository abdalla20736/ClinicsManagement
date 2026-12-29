using ClinicsManagement.Entities;

namespace ClinicsManagement.Repositories.Interfaces;

public interface IAppointmentRepository : IGenericRepository<Appointment>
{
    Task<IEnumerable<Appointment>> GetPatientAppointmentsAsync(int patientId, CancellationToken ct = default);
    Task<Appointment?> GetAppointmentByIdAsync(int id, CancellationToken ct = default);
}
