using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.API.DTOs.PharmacyDispense
{
    public class DispenseRejectDto
    {
        [Required]
        public string RejectionReason { get; set; } = string.Empty;

    }
}
