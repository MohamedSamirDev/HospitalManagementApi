using HospitalManagement.API.Enums;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.API.DTOs.Room
{
    public class CreateRoomDto
    {
        [Required]
        [MaxLength(20)]
        public string RoomNumber { get; set; } = string.Empty;
        [Required]
        public RoomType Type { get; set; }

        [Required]
        [Range(1, 100)]
        public int Floor { get; set; }

        [Required]
        [Range(1, 50)]
        public int Capacity { get; set; }
    }
}
