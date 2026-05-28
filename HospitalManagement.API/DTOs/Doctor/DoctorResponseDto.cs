namespace HospitalManagement.API.DTOs.Doctor
{
    public class DoctorResponseDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public decimal ConsultationFee { get; set; }
        public string WorkingDays { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
        public int SpecialtyId { get; set; }
        public string SpecialtyName { get; set; } = string.Empty;


    }
}
