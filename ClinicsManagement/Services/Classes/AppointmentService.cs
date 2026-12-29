using AutoMapper;
using ClinicsManagement.DTOs.Appointments;
using ClinicsManagement.DTOs.Clinics;
using ClinicsManagement.Entities;
using ClinicsManagement.Entities.Enums;
using ClinicsManagement.Exceptions;
using ClinicsManagement.Repositories.Classes;
using ClinicsManagement.Repositories.Interfaces;
using ClinicsManagement.Services.Interfaces;

namespace ClinicsManagement.Services.Classes
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IGenericRepository<Patient> _patientRepository;

        private readonly IGenericRepository<Doctor> _doctorRepository;
        private readonly IMapper _mapper;

        public AppointmentService(IAppointmentRepository appointmentRepository, IGenericRepository<Patient> patientRepository, IMapper mapper, IGenericRepository<Doctor> doctorRepository)
        {
            _appointmentRepository = appointmentRepository;
            _patientRepository = patientRepository;
            _mapper = mapper;
            _doctorRepository = doctorRepository;
        }

        public async Task<IEnumerable<AppointmentDto>> GetPatientAppointmentsAsync(int patientId, CancellationToken ct = default)
        {
            var patientExists = await _patientRepository.AnyAsync(p => p.Id == patientId, ct);

            if (!patientExists)
                throw new NotFoundException("Patient not found.");

            var appointments = await _appointmentRepository.GetPatientAppointmentsAsync(patientId, ct);

            return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
        }

        public async Task CreateAppointmentAsync(CreateAppointmentDto dto, CancellationToken ct = default)
        {
            if (dto.EndTime <= dto.StartTime)
                throw new BadRequestException("End time must be greater than start time.");

            var patientExists = await _patientRepository.AnyAsync(p => p.Id == dto.PatientId, ct);

            if (!patientExists)
                throw new NotFoundException("Patient not found.");

            var hasConflict = await _appointmentRepository.AnyAsync(
                a => a.PatientId == dto.PatientId
                     && a.AppointmentDate == dto.AppointmentDate
                     && a.Status == AppointmentStatus.Scheduled
                     && a.StartTime < dto.EndTime
                     && a.EndTime > dto.StartTime,
                ct);

            if (hasConflict)
                throw new ConflictException("Patient already has an appointment during this time.");

            var appointment = _mapper.Map<Appointment>(dto);

            await _appointmentRepository.AddAsync(appointment, ct);
            await _appointmentRepository.SaveChangesAsync(ct);
        }

        public async Task<AppointmentDto?> GetAppointmentByIdAsync(int id, CancellationToken ct = default)
        {
            var appointment = await _appointmentRepository.GetAppointmentByIdAsync(id, ct);

            return appointment is null ? null : _mapper.Map<AppointmentDto>(appointment);
        }

        public async Task UpdateAppointmentAsync(int id, UpdateAppointmentDto dto, CancellationToken ct = default)
        {
            if (dto.EndTime <= dto.StartTime)
                throw new BadRequestException("End time must be greater than start time.");

            var appointment = await _appointmentRepository.GetByIdAsync(id, ct);

            if (appointment is null)
                throw new NotFoundException("Appointment not found.");

            var patientExists = await _patientRepository.AnyAsync(p => p.Id == dto.PatientId, ct);

            if (!patientExists)
                throw new NotFoundException("Patient not found.");

            var doctorExists = await _doctorRepository.AnyAsync(d => d.Id == dto.DoctorId, ct);

            if (!doctorExists)
                throw new NotFoundException("Doctor not found.");

            if (dto.Status == AppointmentStatus.Scheduled)
            {
                var hasConflict = await _appointmentRepository.AnyAsync(
                    a => a.Id != id
                         && a.PatientId == dto.PatientId
                         && a.AppointmentDate == dto.AppointmentDate
                         && a.Status == AppointmentStatus.Scheduled
                         && a.StartTime < dto.EndTime
                         && a.EndTime > dto.StartTime,
                    ct);

                if (hasConflict)
                    throw new ConflictException("Patient already has an appointment during this time.");
            }

            _mapper.Map(dto, appointment);

            await _appointmentRepository.SaveChangesAsync(ct);
        }

        public async Task DeleteAppointmentAsync(int id, CancellationToken ct = default)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(id, ct);

            if (appointment is null)
                throw new NotFoundException("Appointment not found.");

            await _appointmentRepository.DeleteAsync(appointment);
            await _appointmentRepository.SaveChangesAsync(ct);
        }
    }
}
