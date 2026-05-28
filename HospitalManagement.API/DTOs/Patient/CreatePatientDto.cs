using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.API.DTOs.Patient
{
    //Create,Update
    public class CreatePatientDto
    {
        [Required]
        public string FullName { get; set; } = string.Empty;
        [Required]
        [Range(0,150)]
        public int Age { get; set; }

        [Required]
        // الجنس: Male أو Female
        public string Gender { get; set; } = string.Empty;
        [Required]
        public string Phone { get; set; } = string.Empty;
        [Required]
        public string NationalId { get; set; } = string.Empty;

        // فصيلة الدم: A+, B-, O+, إلخ
        public string? BloodType { get; set; }

        public string? Address { get; set; }

        // جهة الاتصال في حالة الطوارئ
        public string? EmergencyContact { get; set; }
    }
}
