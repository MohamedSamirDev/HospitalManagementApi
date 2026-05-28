using HospitalManagement.API.Enums;

namespace HospitalManagement.API.DTOs.Secretary
{
    public class SecretaryUpdateDto
    {
        public string? Phone { get; set; }
        public EShift Shift { get; set; }
        public int? AssignedDoctorId { get; set; }
        public bool IsActive { get; set; }
    }
}
