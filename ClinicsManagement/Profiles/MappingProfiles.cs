using AutoMapper;
using ClinicsManagement.DTOs.Clinics;
using ClinicsManagement.Entities;

namespace ClinicsManagement.Profiles
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            MapClinic();
            MapDoctor();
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
    }
}
