namespace HospitalManagement.API.DTOs.Invoice
{
    public class InvoiceItemResponseDto
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Type { get; set; } = string.Empty;

    }
}
