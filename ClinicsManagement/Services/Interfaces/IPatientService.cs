using ClinicsManagement.DTOs.Clinics;
using ClinicsManagement.DTOs.Patients;

namespace ClinicsManagement.Services.Interfaces;

public interface IPatientService
{
    Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct = default);
    Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<PatientDto> CreateAsync(CreatePatientDto doctorDto, CancellationToken ct = default);

    Task<bool> UpdateAsync(int id, UpdatePatientDto doctorDto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);

}
