using AutoMapper;
using ClinicsManagement.DTOs.Doctors;
using ClinicsManagement.Entities;
using ClinicsManagement.Entities.Enums;
using ClinicsManagement.Exceptions;
using ClinicsManagement.Repositories.Classes;
using ClinicsManagement.Repositories.Interfaces;
using ClinicsManagement.Services.Interfaces;

namespace ClinicsManagement.Services.Classes;

public class DoctorService : IDoctorService
{
    private readonly IDoctorRepository _doctorRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IMapper _mapper;
    public DoctorService(IDoctorRepository doctorRepository, IMapper mapper, IAppointmentRepository appointmentRepository)
    {
        _doctorRepository = doctorRepository;
        _mapper = mapper;
        _appointmentRepository = appointmentRepository;
    }

    public async Task<DoctorDto> CreateAsync(CreateDoctorDto doctorDto, CancellationToken ct = default)
    {
        var emailExists = await _doctorRepository.AnyAsync( d => d.Email == doctorDto.Email, ct);

        if (emailExists)
            throw new BadRequestException("Email already exists.");

        var phoneExists = await _doctorRepository.AnyAsync(d => d.Phone == doctorDto.Phone, ct);

        if (phoneExists)
            throw new BadRequestException("Phone already exists.");

        var doctor = _mapper.Map<Doctor>(doctorDto);
        await _doctorRepository.AddAsync(doctor, ct);
        return _mapper.Map<DoctorDto>(doctor);  
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var doctor = await _doctorRepository.GetByIdAsync(id, ct);
        if (doctor is null)
            return false;

        var hasUpcomingAppointments = await _appointmentRepository.AnyAsync(a => a.DoctorId == id && a.AppointmentDate >= DateTime.Today && a.Status == AppointmentStatus.Scheduled, ct);

        if (hasUpcomingAppointments)
            throw new ConflictException("Cannot delete a doctor who has upcoming appointments.");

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


        var emailExists = await _doctorRepository.AnyAsync(
            d => d.Email == doctorDto.Email && d.Id != id, ct);

        if (emailExists)
            throw new BadRequestException("Email already exists.");

        var phoneExists = await _doctorRepository.AnyAsync(d => d.Phone == doctorDto.Phone && d.Id != id, ct);

        if (phoneExists)
            throw new BadRequestException("Phone already exists.");

        _mapper.Map(doctorDto, doctor);
        var result = await _doctorRepository.UpdateAsync(doctor, ct);
        return result > 0;
    }
}
