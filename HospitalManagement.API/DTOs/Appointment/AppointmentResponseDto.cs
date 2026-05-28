namespace HospitalManagement.API.DTOs.Appointment
{
    public class AppointmentResponseDto
    {
        public int Id { get; set; }

        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;

        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public string DoctorSpecialty { get; set; } = string.Empty;

        // بيانات السكرتيرة اللي حجزت
        public int? SecretaryId { get; set; }
        public string? SecretaryName { get; set; }
        public string? SecretaryShift { get; set; }

        public DateTime Date { get; set; }
        public TimeSpan Time { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Notes { get; set; }
    }
}
