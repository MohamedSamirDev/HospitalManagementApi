using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.API.DTOs.Shift
{
    public class ShiftCreateDto
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }
    }

}
