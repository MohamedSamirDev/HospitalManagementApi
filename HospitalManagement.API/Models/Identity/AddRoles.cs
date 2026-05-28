using Microsoft.AspNetCore.Identity;

namespace HospitalManagement.API.Models.Identity
{
    public static class AppRoles
    {
        public const string Admin = "Admin";
        public const string Secretary = "Secretary";
        public const string Doctor = "Doctor";
        public const string Pharmacist = "Pharmacist";
        public const string Nurse = "Nurse";
        public const string Patient = "Patient";
    }

}
