using ClinicsManagement.DTOs.Clinics;

namespace ClinicsManagement.Services.Interfaces;

public interface IClinicService
{
    Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default);
    Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ClinicDto> CreateAsync(CreateClinicDto clinicDto, CancellationToken ct = default);

    Task<bool> UpdateAsync(int id, UpdateClinicDto clinicDto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);

    Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto clinicDto, CancellationToken ct = default);
}
