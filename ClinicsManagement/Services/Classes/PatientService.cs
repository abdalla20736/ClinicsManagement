using AutoMapper;
using ClinicsManagement.DTOs.Clinics;
using ClinicsManagement.DTOs.Patients;
using ClinicsManagement.Entities;
using ClinicsManagement.Exceptions;
using ClinicsManagement.Repositories.Classes;
using ClinicsManagement.Repositories.Interfaces;
using ClinicsManagement.Services.Interfaces;

namespace ClinicsManagement.Services.Classes;

public class PatientService : IPatientService
{
    private readonly IGenericRepository<Patient> _patientRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IMapper _mapper;
    public PatientService(IGenericRepository<Patient> patientRepository, IMapper mapper,IAppointmentRepository appointmentRepository)
    {
        _patientRepository = patientRepository;
        _mapper = mapper;
        _appointmentRepository = appointmentRepository;
    }

    public async Task<PatientDto> CreateAsync(CreatePatientDto patientDto, CancellationToken ct = default)
    {
        if (await _patientRepository.AnyAsync(p => p.Phone == patientDto.Phone,ct ))
            throw new ConflictException($"A patient with phone number {patientDto.Phone} already exists.");

       var patient = _mapper.Map<Patient>(patientDto);
        await _patientRepository.AddAsync(patient, ct);
        return _mapper.Map<PatientDto>(patient);  
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var patient = await _patientRepository.GetByIdAsync(id, ct);
        if (patient is null)
            return false;

        var hasAppointments = await _appointmentRepository.AnyAsync( a => a.PatientId == id, ct);

        if (hasAppointments)
            throw new ConflictException("Cannot delete a patient who has appointments.");

        var result = await _patientRepository.DeleteAsync(patient, ct);
        return result > 0;
    }

    public async Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct = default)
    {
        var patients = await _patientRepository.GetAllAsync(ct);
        return _mapper.Map<IEnumerable<PatientDto>>(patients);
    }

    public async Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var patient = await _patientRepository.GetByIdAsync(id, ct);
        if (patient is null)
            return null;

        return _mapper.Map<PatientDto?>(patient);
    }

    public async Task<bool> UpdateAsync(int id, UpdatePatientDto patientDto, CancellationToken ct = default)
    {
        var patient = await _patientRepository.GetByIdAsync(id, ct);
        if (patient is null)
            return false;

        if (await _patientRepository.AnyAsync(p => p.Phone == patientDto.Phone && p.Id != id, ct))
            throw new ConflictException($"A patient with phone number {patientDto.Phone} already exists.");


        _mapper.Map(patientDto, patient);
        var result = await _patientRepository.UpdateAsync(patient, ct);
        return result > 0;
    }
}
