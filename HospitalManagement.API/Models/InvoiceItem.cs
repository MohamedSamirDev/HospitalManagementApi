using HospitalManagement.API.Enums;

namespace HospitalManagement.API.Models
{
    public class InvoiceItem
    {
        public int Id { get; set; }

        public int InvoiceId { get; set; }

        // وصف البند — مثلاً: 'كشف دكتور قلب' أو 'إيجار سرير ICU'
        public string Description { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public InvoiceItemType Type { get; set; }

        // Navigation Property
        public Invoice Invoice { get; set; } = null!;

    }
}
