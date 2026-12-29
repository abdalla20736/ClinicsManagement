using AutoMapper;
using ClinicsManagement.DTOs.Clinics;
using ClinicsManagement.Entities;
using ClinicsManagement.Exceptions;
using ClinicsManagement.Repositories.Interfaces;
using ClinicsManagement.Services.Interfaces;

namespace ClinicsManagement.Services.Classes;

public class ClinicService : IClinicService
{
    private readonly IGenericRepository<Clinic> _clinicRepository;
    private readonly IMapper _mapper;
    public ClinicService(IGenericRepository<Clinic> clinicRepository, IMapper mapper)
    {
        _clinicRepository = clinicRepository;
        _mapper = mapper;
    }
    public async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto clinicDto, CancellationToken ct = default)
    {
        var clinic = await _clinicRepository.GetByIdAsync(id, ct);
        if (clinic is null)
            return false;

        clinic.IsActive = clinicDto.IsActive;
        var result = await _clinicRepository.UpdateAsync(clinic, ct);
        return result > 0;
    }

    public async Task<ClinicDto> CreateAsync(CreateClinicDto clinicDto, CancellationToken ct = default)
    {
       var clinic = _mapper.Map<Clinic>(clinicDto);
        await _clinicRepository.AddAsync(clinic, ct);
        return _mapper.Map<ClinicDto>(clinic);  
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var clinic = await _clinicRepository.GetByIdAsync(id, ct);
        if (clinic is null)
            return false;

        var result = await _clinicRepository.DeleteAsync(clinic, ct);
        return result > 0;
    }

    public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default)
    {
        var clinics = await _clinicRepository.GetAllAsync(ct);
        return _mapper.Map<IEnumerable<ClinicDto>>(clinics);
    }

    public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var clinic = await _clinicRepository.GetByIdAsync(id, ct);
        if (clinic is null)
            return null;

        return _mapper.Map<ClinicDto?>(clinic);
    }

    public async Task<bool> UpdateAsync(int id, UpdateClinicDto clinicDto, CancellationToken ct = default)
    {
        var clinic = await _clinicRepository.GetByIdAsync(id, ct);
        if (clinic is null)
            return false;

        if(await _clinicRepository.AnyAsync(c => c.Name == clinicDto.Name, ct))
            throw new ConflictException($"Clinic with name '{clinicDto.Name}' already exists.");    

        _mapper.Map(clinicDto, clinic);
        var result = await _clinicRepository.UpdateAsync(clinic, ct);
        return result > 0;
    }
}
