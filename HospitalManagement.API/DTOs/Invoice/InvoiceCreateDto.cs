using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.API.DTOs.Invoice
{
    public class InvoiceCreateDto
    {
        [Required]
        public int PatientId { get; set; }

        // اختياري — ممكن فاتورة موعد أو دخول أو الاتنين
        public int? AppointmentId { get; set; }
        public int? AdmissionId { get; set; }

        // لازم يكون فيه بند واحد على الأقل
        [Required]
        [MinLength(1)]
        public List<InvoiceItemCreateDto> Items { get; set; } = new();

    }
}
