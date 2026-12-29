using AutoMapper;
using ClinicsManagement.DTOs.Appointments;
using ClinicsManagement.DTOs.Clinics;
using ClinicsManagement.DTOs.Doctors;
using ClinicsManagement.DTOs.Patients;
using ClinicsManagement.Entities;

namespace ClinicsManagement.Profiles
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            MapClinic();
            MapDoctor();
            MapPatient();
            MapAppointment();
        }

        private void MapClinic()
        {
            CreateMap<Clinic, ClinicDto>().ReverseMap();
            CreateMap<Clinic, CreateClinicDto>().ReverseMap();
            CreateMap<Clinic, UpdateClinicDto>().ReverseMap();
            CreateMap<Clinic, UpdateClinicStatusDto>().ReverseMap();
        }

        private void MapDoctor()
        {
            CreateMap<Doctor, DoctorDto>().ReverseMap();
            CreateMap<Doctor, CreateDoctorDto>().ReverseMap();
            CreateMap<Doctor, UpdateDoctorDto>().ReverseMap();

        }

        private void MapPatient()
        {
            CreateMap<Patient, PatientDto>().ReverseMap();
            CreateMap<Patient, CreatePatientDto>().ReverseMap();
            CreateMap<Patient, UpdatePatientDto>().ReverseMap();
        }

        private void MapAppointment()
        {
            CreateMap<CreateAppointmentDto, Appointment>();

            CreateMap<UpdateAppointmentDto, Appointment>();

            CreateMap<Appointment, AppointmentDto>()
                .ForMember(dest => dest.PatientName,
                    opt => opt.MapFrom(src => src.Patient.FullName))
                .ForMember(dest => dest.DoctorName,
                    opt => opt.MapFrom(src => src.Doctor.FullName));
        }
    }
}
