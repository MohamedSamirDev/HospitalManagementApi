namespace HospitalManagement.API.DTOs.PharmacyDispense
{
    public class DispenseItemDto
    {
        public string MedicineName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string Dosage { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;

    }
}
