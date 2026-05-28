namespace HospitalManagement.API.DTOs.Medicine
{
    public class MedicineResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Stock { get; set; }
        public string Unit { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        // تحذير لو الـ Stock وصل للحد الأدنى
        public bool IsLowStock => Stock < 10;

        // تحذير لو الدواء قرب تاريخ انتهائه (30 يوم)
        public bool IsNearExpiry => ExpiryDate <= DateTime.UtcNow.AddDays(30);

    }
}
