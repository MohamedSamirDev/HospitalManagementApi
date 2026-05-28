namespace HospitalManagement.API.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        // رسوم الاستشارة
        public decimal ConsultationFee { get; set; }

        //  "Saturday,Sunday,Monday"
        public string WorkingDays { get; set; } = string.Empty;

        public bool IsAvailable { get; set; } = true;

        // Foreign Key للتخصص
        public int SpecialtyId { get; set; }

        // Navigation Property — التخصص بتاع الدكتور
        public Specialty Specialty { get; set; } = null!;

        //Navigation Property — المواعيد بتاعة الدكتور
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    }
}
