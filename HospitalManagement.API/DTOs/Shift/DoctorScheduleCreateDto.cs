using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.API.DTOs.Shift
{
    public class DoctorScheduleCreateDto
    {
        [Required]
        public int DoctorId { get; set; }

        [Required]
        public int ShiftId { get; set; }

        [Required]
        [MaxLength(20)]
        public string DayOfWeek { get; set; } = string.Empty;

        public bool IsAvailable { get; set; } = true;

    }
}
