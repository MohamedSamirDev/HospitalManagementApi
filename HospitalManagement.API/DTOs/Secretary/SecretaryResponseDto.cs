namespace HospitalManagement.API.DTOs.Secretary
{
    public class SecretaryResponseDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string Shift { get; set; } = string.Empty;
        public int? AssignedDoctorId { get; set; }
        public string? AssignedDoctorName { get; set; }
        public DateTime HireDate { get; set; }
        public bool IsActive { get; set; }
    }
}
