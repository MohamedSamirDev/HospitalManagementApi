using Microsoft.AspNetCore.Identity;

namespace HospitalManagement.API.Models.Identity
{
    public class ApplicationUser:IdentityUser
    {
        public string FullName {  get; set; }=string.Empty;
        public string? PhoneNumber {  get; set; }

        public DateTime CreatedAt {  get; set; }=DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
        public Secretary? Secretary { get; set; }
    }

}

