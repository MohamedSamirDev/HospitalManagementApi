using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.API.DTOs.PharmacyDispense
{
    public class DispenseCreateDto
    {
        [Required]
        public int PrescriptionId { get; set; }
    }

}

