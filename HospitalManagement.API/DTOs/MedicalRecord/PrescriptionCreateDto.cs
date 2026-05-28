using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.API.DTOs.MedicalRecord
{
    public class PrescriptionCreateDto
    {
        [Required]
        public int MedicalRecordId { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }

        // لازم يكون فيه دواء واحد على الأقل
        [Required]
        [MinLength(1)]
        public List<PrescriptionItemCreateDto> Items { get; set; } = new();

    }
}
