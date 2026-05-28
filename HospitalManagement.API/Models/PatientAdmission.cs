namespace HospitalManagement.API.Models
{
    public class PatientAdmission
    {
        public int Id { get; set; }

        // Foreign Keys
        public int PatientId { get; set; }
        public int BedId { get; set; }
        public int DoctorId { get; set; }

        public DateTime AdmissionDate { get; set; } = DateTime.UtcNow;

        // null لحد ما المريض يخرج
        public DateTime? DischargeDate { get; set; }

        // سبب الدخول
        public string Reason { get; set; } = string.Empty;

        // Navigation Properties
        public Patient Patient { get; set; } = null!;
        public Bed Bed { get; set; } = null!;
        public Doctor Doctor { get; set; } = null!;

    }
}
