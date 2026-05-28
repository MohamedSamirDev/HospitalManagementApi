using HospitalManagement.API.Enums;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.API.DTOs.Bed
{
    public class CreateBedDto
    {
        [Required]
        public string BedNumber { get; set; } = string.Empty;
        //FK
        [Required]
        public int RoomId { get; set; }
    }
}
