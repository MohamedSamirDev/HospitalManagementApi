using AutoMapper;
using HospitalManagement.API.DTOs.Appointment;
using HospitalManagement.API.DTOs.Doctor;
using HospitalManagement.API.DTOs.Patient;
using HospitalManagement.API.DTOs.Specialty;
using HospitalManagement.API.Models;

namespace HospitalManagement.API.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Specialty
            CreateMap<Specialty, SpecialtyResponseDto>()
                .ForMember(dest => dest.DoctorsCount,
                           opt => opt.MapFrom(src => src.Doctors.Count));
            CreateMap<CreateSpecialtyDto, Specialty>();

            // Doctor
            CreateMap<Doctor, DoctorResponseDto>()
                .ForMember(dest => dest.SpecialtyName,
                           opt => opt.MapFrom(src => src.Specialty.Name));
            CreateMap<CreateDoctorDto, Doctor>();

            // Patient
            CreateMap<Patient, PatientResponseDto>();
            CreateMap<CreatePatientDto, Patient>();

            // Appointment ✅
            CreateMap<Appointment, AppointmentResponseDto>()
                .ForMember(dest => dest.PatientName,
                           opt => opt.MapFrom(src => src.Patient.FullName))

                .ForMember(dest => dest.DoctorName,
                           opt => opt.MapFrom(src => src.Doctor.FullName))

                .ForMember(dest => dest.DoctorSpecialty,
                           opt => opt.MapFrom(src => src.Doctor.Specialty.Name))

                .ForMember(dest => dest.SecretaryName,
                           opt => opt.MapFrom(src => src.Secretary != null
                               ? src.Secretary.FullName : null))

                .ForMember(dest => dest.SecretaryShift,
                           opt => opt.MapFrom(src => src.Secretary != null
                               ? src.Secretary.Shift.ToString() : null))

                .ForMember(dest => dest.Status,
                           opt => opt.MapFrom(src => src.Status.ToString()));

            CreateMap<CreateAppointmentDto, Appointment>();
        }
    }
}