namespace HospitalManagement.API.Models
{
    public class Medicine
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // الكمية المتاحة في الصيدلية
        public int Stock { get; set; }

        // وحدة القياس: حبة، شراب، أمبول...
        public string Unit { get; set; } = string.Empty;

        // السعر
        public decimal Price { get; set; }

        // تاريخ الانتهاء
        public DateTime ExpiryDate { get; set; }

        // Foreign Key للتصنيف
        public int CategoryId { get; set; }

        // Navigation Properties
        public MedicineCategory Category { get; set; } = null!;
        public ICollection<PrescriptionItem> PrescriptionItems { get; set; }
            = new List<PrescriptionItem>();


    }
}
