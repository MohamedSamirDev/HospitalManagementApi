namespace HospitalManagement.API.DTOs.Doctor
{
    public class DoctorSummaryDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
