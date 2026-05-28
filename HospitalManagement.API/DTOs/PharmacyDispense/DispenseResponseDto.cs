namespace HospitalManagement.API.DTOs.PharmacyDispense
{
    public class DispenseResponseDto
    {
        public int Id { get; set; }
        public int PrescriptionId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string PharmacistId { get; set; } = string.Empty;
        public DateTime DispenseDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? RejectionReason { get; set; }

        // تفاصيل الأدوية اللي اتصرفت
        public List<DispenseItemDto> Items { get; set; } = new();

    }
}
