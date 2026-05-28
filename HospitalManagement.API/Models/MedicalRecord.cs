namespace HospitalManagement.API.Models
{
    public class MedicalRecord
    {
        public int Id { get; set; }

        // Foreign Keys
        public int PatientId { get; set; }
        public int DoctorId { get; set; }

        // nullable — الموعد اختياري
        public int? AppointmentId { get; set; }

        public string Diagnosis { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public Patient Patient { get; set; } = null!;
        public Doctor Doctor { get; set; } = null!;
        public Appointment? Appointment { get; set; }

        // سجل واحد ممكن يكون فيه أكتر من وصفة
        public ICollection<Prescription> Prescriptions { get; set; }
            = new List<Prescription>();

    }
}
