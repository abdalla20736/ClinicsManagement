using ClinicsManagement.Entities;

namespace ClinicsManagement.Repositories.Interfaces;

public interface IDoctorRepository : IGenericRepository<Doctor>
{
    Task<IEnumerable<Doctor>> GetAllWithClinicInfoAsync(CancellationToken ct = default);
    Task<Doctor?> GetByIdWithClinicInfoAsync(int id, CancellationToken ct = default);

}
