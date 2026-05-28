using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.API.DTOs.MedicalRecord
{
    public class PrescriptionItemCreateDto
    {
        [Required]
        public int MedicineId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Dosage { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Duration { get; set; } = string.Empty;

        [Required]
        [Range(1, 1000)]
        public int Quantity { get; set; }

    }
}
