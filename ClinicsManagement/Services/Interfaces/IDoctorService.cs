using ClinicsManagement.DTOs.Clinics;
using ClinicsManagement.DTOs.Doctors;

namespace ClinicsManagement.Services.Interfaces;

public interface IDoctorService
{
    Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default);
    Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<DoctorDto> CreateAsync(CreateDoctorDto doctorDto, CancellationToken ct = default);

    Task<bool> UpdateAsync(int id, UpdateDoctorDto doctorDto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);

}
