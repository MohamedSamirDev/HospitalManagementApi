using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.API.DTOs.Specialty
{
    public class CreateSpecialtyDto
    {
        //Create,Update
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}
