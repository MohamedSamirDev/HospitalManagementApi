using HospitalManagement.API.Enums;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.API.DTOs.Invoice
{
    public class InvoiceUpdateStatusDto
    {
        [Required]
        public InvoiceStatus Status { get; set; }

    }
}
