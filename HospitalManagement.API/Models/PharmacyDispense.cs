using HospitalManagement.API.Enums;

namespace HospitalManagement.API.Models
{
    public class PharmacyDispense
    {
        public int Id { get; set; }

        // الوصفة اللي بنصرفها
        public int PrescriptionId { get; set; }

        // Id الصيدلاني من جدول Users (string لأنه Identity)
        public string PharmacistId { get; set; } = string.Empty;

        public DateTime DispenseDate { get; set; } = DateTime.UtcNow;

        public DispenseStatus Status { get; set; } = DispenseStatus.Pending;

        // سبب الرفض لو Status == Rejected
        public string? RejectionReason { get; set; }

        // Navigation Properties
        public Prescription Prescription { get; set; } = null!;

    }
}
