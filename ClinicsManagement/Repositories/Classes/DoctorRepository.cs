using ClinicsManagement.Contexts;
using ClinicsManagement.Entities;
using ClinicsManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicsManagement.Repositories.Classes
{
    public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
    {
        private readonly ClinicDbContext _dbContext;
        public DoctorRepository(ClinicDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Doctor>> GetAllWithClinicInfoAsync(CancellationToken ct = default)
        {
            var doctors = await _dbContext.Doctors.AsNoTracking().Include(d => d.Clinic).ToListAsync(ct);
            return doctors;
        }

        public async Task<Doctor?> GetByIdWithClinicInfoAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _dbContext.Doctors.Include(d => d.Clinic).FirstOrDefaultAsync(d => d.Id == id, ct);
            return doctor;
        }
    }
}
