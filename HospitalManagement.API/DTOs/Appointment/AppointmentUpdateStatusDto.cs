using HospitalManagement.API.Enums;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.API.DTOs.Appointment
{
    public class AppointmentUpdateStatusDto
    {
        [Required]
        public AppointmentStatus Status { get; set; }

    }
}
