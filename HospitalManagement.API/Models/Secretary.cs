using HospitalManagement.API.Enums;
using HospitalManagement.API.Models.Identity;

namespace HospitalManagement.API.Models
{

    public class Secretary
    {
        public int Id { get; set; }

        public string FullName { get; set; } = null!;
        public string? Phone { get; set; }
        public EShift Shift { get; set; } = EShift.Morning;


        public DateTime HireDate { get; set; }
        public bool IsActive { get; set; } = true;
        // FK 
        public int? AssignedDoctorId { get; set; }

        // FK → ApplicationUser
        public string UserId { get; set; } = null!;

        // Navigation Properties
        public ApplicationUser User { get; set; } = null!;
        public Doctor? AssignedDoctor { get; set; }

    }
}


