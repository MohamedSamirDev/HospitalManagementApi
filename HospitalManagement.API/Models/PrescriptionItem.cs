namespace HospitalManagement.API.Models
{
    public class PrescriptionItem
    {
        public int Id { get; set; }

        // Foreign Keys
        public int PrescriptionId { get; set; }
        public int MedicineId { get; set; }

        // مثال: "500mg مرتين يومياً"
        public string Dosage { get; set; } = string.Empty;

        // مثال: "7 أيام"
        public string Duration { get; set; } = string.Empty;

        // الكمية المطلوبة للصرف من الصيدلية
        public int Quantity { get; set; }

        // Navigation Properties
        public Prescription Prescription { get; set; } = null!;
        public Medicine Medicine { get; set; } = null!;
    }

}

