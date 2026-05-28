using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.API.DTOs.MedicineCategory
{
    public class MedicineCategoryCreateDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

    }
}
