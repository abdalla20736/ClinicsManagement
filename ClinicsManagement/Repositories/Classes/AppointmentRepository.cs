using ClinicsManagement.Contexts;
using ClinicsManagement.Entities;
using ClinicsManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicsManagement.Repositories.Classes;

public class AppointmentRepository : GenericRepository<Appointment>, IAppointmentRepository
{
    private readonly ClinicDbContext _context;
    public AppointmentRepository(ClinicDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Appointment>> GetPatientAppointmentsAsync(int patientId, CancellationToken ct = default)
    {
        return await _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Where(a => a.PatientId == patientId)
            .ToListAsync(ct);
    }
    public async Task<Appointment?> GetAppointmentByIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .FirstOrDefaultAsync(a => a.Id == id, ct);
    }
}