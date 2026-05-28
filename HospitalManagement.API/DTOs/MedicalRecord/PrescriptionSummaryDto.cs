namespace HospitalManagement.API.DTOs.MedicalRecord
{
    public class PrescriptionSummaryDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int ItemsCount { get; set; }

    }
}
