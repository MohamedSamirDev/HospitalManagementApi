using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.API.DTOs.Shift
{
    public class NurseScheduleCreateDto
    {
        [Required]
        public string NurseId { get; set; } = string.Empty;

        [Required]
        public int RoomId { get; set; }

        [Required]
        public int ShiftId { get; set; }

        [Required]
        public DateTime Date { get; set; }

    }
}
