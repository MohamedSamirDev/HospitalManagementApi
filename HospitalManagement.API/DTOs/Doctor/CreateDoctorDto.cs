using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.API.DTOs.Doctor
{
    public class CreateDoctorDto
    {
        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Phone { get; set; } = string.Empty;

        [Range(0, 100000)]
        public decimal ConsultationFee { get; set; }

        // مثلاً: "Saturday,Sunday,Monday"
        [Required]
        public string WorkingDays { get; set; } = string.Empty;

        [Required]
        public int SpecialtyId { get; set; }

    }
}
