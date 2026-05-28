using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.API.DTOs.MedicalRecord
{
    public class MedicalRecordCreateDto
    {
        [Required]
        public int PatientId { get; set; }

        // Id الدكتور من جدول Doctors
        [Required]
        public int DoctorId { get; set; }

        // اختياري — ممكن يكون مرتبط بموعد أو لا
        public int? AppointmentId { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Diagnosis { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Notes { get; set; }

    }
}
