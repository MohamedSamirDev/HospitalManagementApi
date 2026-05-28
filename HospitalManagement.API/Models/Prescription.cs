namespace HospitalManagement.API.Models
{
    public class Prescription
    {
        public int Id { get; set; }

        // Foreign Keys
        public int MedicalRecordId { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }

        public DateTime Date { get; set; } = DateTime.UtcNow;
        public string? Notes { get; set; }

        // Navigation Properties
        public MedicalRecord MedicalRecord { get; set; } = null!;
        public Patient Patient { get; set; } = null!;
        public Doctor Doctor { get; set; } = null!;

        // الأدوية جوا الوصفة
        public ICollection<PrescriptionItem> Items { get; set; }
            = new List<PrescriptionItem>();
    }

}

