namespace HospitalManagement.API.DTOs.Patient
{
    public class PatientResponseDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int Age { get; set; }

        // الجنس: Male أو Female
        public string Gender { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;
        public string NationalId { get; set; } = string.Empty;

        // فصيلة الدم: A+, B-, O+, إلخ
        public string? BloodType { get; set; }

        public string? Address { get; set; }

        // جهة الاتصال في حالة الطوارئ
        public string? EmergencyContact { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
