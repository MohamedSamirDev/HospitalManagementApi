namespace HospitalManagement.API.DTOs.MedicalRecord
{
    public class PrescriptionResponseDto
    {
        public int Id { get; set; }
        public int MedicalRecordId { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string? Notes { get; set; }
        public List<PrescriptionItemResponseDto> Items { get; set; } = new();

    }
}
