using HospitalManagement.API.Enums;
using System.Collections;
using System.ComponentModel.DataAnnotations;
using HospitalManagement.API.Enums;

namespace HospitalManagement.API.DTOs.Secretary
{
    public class SecretaryCreateDto
    {
        [Required]
        public string FullName { get; set; } = null!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        public string Password { get; set; } = null!;

        // بيانات الـ Secretary Profile
        public string? Phone { get; set; }
        public EShift Shift { get; set; } = EShift.Morning;
        public int? AssignedDoctorId { get; set; }
        public DateTime HireDate { get; set; } = DateTime.UtcNow;
    }
}
