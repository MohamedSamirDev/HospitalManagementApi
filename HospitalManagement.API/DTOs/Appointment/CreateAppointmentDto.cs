using HospitalManagement.API.Enums;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.API.DTOs.Appointment
{
    public class CreateAppointmentDto
    {
        [Required]
        public int PatientId { get; set; }

        [Required]
        public int DoctorId { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        public TimeSpan Time { get; set; }

        public string? Notes { get; set; }
    }
}
