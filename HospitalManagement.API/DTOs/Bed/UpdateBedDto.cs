using HospitalManagement.API.Enums;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.API.DTOs.Bed
{
    public class UpdateBedDto
    {
        [Required]
        public BedStatus Status { get; set; } = BedStatus.Available;
    }
}
