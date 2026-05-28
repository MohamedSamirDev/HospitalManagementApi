namespace HospitalManagement.API.DTOs.MedicalRecord
{
    public class MedicalRecordResponseDto
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public int? AppointmentId { get; set; }
        public string Diagnosis { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public DateTime Date { get; set; }

        // الوصفات المرتبطة بالسجل ده
        public List<PrescriptionSummaryDto> Prescriptions { get; set; } = new();
    }

}

