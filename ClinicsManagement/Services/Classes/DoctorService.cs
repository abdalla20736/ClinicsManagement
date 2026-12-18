using AutoMapper;
using ClinicsManagement.DTOs.Clinics;
using ClinicsManagement.Entities;
using ClinicsManagement.Repositories.Interfaces;
using ClinicsManagement.Services.Interfaces;

namespace ClinicsManagement.Services.Classes;

public class DoctorService : IDoctorService
{
    private readonly IDoctorRepository _doctorRepository;
    private readonly IMapper _mapper;
    public DoctorService(IDoctorRepository doctorRepository, IMapper mapper)
    {
        _doctorRepository = doctorRepository;
        _mapper = mapper;
    }

    public async Task<DoctorDto> CreateAsync(CreateDoctorDto doctorDto, CancellationToken ct = default)
    {
       var doctor = _mapper.Map<Doctor>(doctorDto);
        await _doctorRepository.AddAsync(doctor, ct);
        return _mapper.Map<DoctorDto>(doctor);  
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var doctor = await _doctorRepository.GetByIdAsync(id, ct);
        if (doctor is null)
            return false;

        var result = await _doctorRepository.DeleteAsync(doctor, ct);
        return result > 0;
    }

    public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
    {
        var doctors = await _doctorRepository.GetAllWithClinicInfoAsync(ct);
        return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
    }

    public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var doctor = await _doctorRepository.GetByIdWithClinicInfoAsync(id, ct);
        if (doctor is null)
            return null;

        return _mapper.Map<DoctorDto?>(doctor);
    }

    public async Task<bool> UpdateAsync(int id, UpdateDoctorDto doctorDto, CancellationToken ct = default)
    {
        var doctor = await _doctorRepository.GetByIdAsync(id, ct);
        if (doctor is null)
            return false;

        _mapper.Map(doctorDto, doctor);
        var result = await _doctorRepository.UpdateAsync(doctor, ct);
        return result > 0;
    }
}
