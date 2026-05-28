using HospitalManagement.API.Enums;

namespace HospitalManagement.API.Models
{
    public class Invoice
    {
        public int Id { get; set; }

        // المريض صاحب الفاتورة
        public int PatientId { get; set; }

        // nullable — ممكن فاتورة لموعد أو لدخول أو للاتنين
        public int? AppointmentId { get; set; }
        public int? AdmissionId { get; set; }

        // الإجمالي — بيتحسب من مجموع الـ Items
        public decimal TotalAmount { get; set; }

        public InvoiceStatus Status { get; set; } = InvoiceStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public Patient Patient { get; set; } = null!;
        public Appointment? Appointment { get; set; }
        public PatientAdmission? Admission { get; set; }

        // البنود التفصيلية للفاتورة
        public ICollection<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();

    }
}
