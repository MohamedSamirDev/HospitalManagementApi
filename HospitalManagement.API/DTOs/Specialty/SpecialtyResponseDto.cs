using HospitalManagement.API.DTOs.Doctor;

namespace HospitalManagement.API.DTOs.Specialty
{
    public class SpecialtyResponseDto
    {
        public int Id {  get; set; }

        public string Name { get; set; }=string.Empty;

        public string? Description { get; set; } 

        public int DoctorsCount {  get; set; }

        public List<DoctorSummaryDto> Doctors { get; set; }=new List<DoctorSummaryDto>();
    }
}
