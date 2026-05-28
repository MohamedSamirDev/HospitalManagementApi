using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.API.DTOs.PatientAdmission
{
    public class AdmissionCreateDto
    {
        [Required]
        public int PatientId { get; set; }

        [Required]
        public int BedId { get; set; }

        [Required]
        public int DoctorId { get; set; }

        [Required]
        public string Reason { get; set; } = string.Empty;

    }
}
