using HospitalManagement.API.Models.Identity;
using Microsoft.AspNetCore.Identity;

namespace HospitalManagement.API.SeedData
{
    public static class DataSeeder
    {
        public static async Task SeedUsersAsync(UserManager<ApplicationUser> userManager)
        {
            var users = new List<(ApplicationUser user, string password, string role)>
            {
                (
                    new ApplicationUser
                    {
                        Id = "5cdb5da4-7d02-49c6-a576-cd355682471c",
                        FullName = "Mohamed Samir ",
                        UserName = "mohamed.samir",
                        Email = "ABoSamir@hospital.com",
                        PhoneNumber = "01000000001",
                        IsActive = true,
                        EmailConfirmed = true
                    },
                    "Admin@123",
                    AppRoles.Admin
                ),

                (
                    new ApplicationUser
                    {
                        Id = "e11e57f9-20c1-456d-a2ff-adf793ca9b3e",
                        FullName = "Nahla Mohamed Saeed",
                        UserName = "nahla.mohamed",
                        Email = "nahla@hospital.com",
                        PhoneNumber = "01000000002",
                        IsActive = true,
                        EmailConfirmed = true
                    },
                    "Secretary@123",
                    AppRoles.Secretary
                ),

                (
                    new ApplicationUser
                    {
                        Id = "b4e8e2a7-ccc9-47ea-b4ea-bfce198bd513",
                        FullName = "Sara Ahmed Ali",
                        UserName = "sara.ahmed",
                        Email = "sara@hospital.com",
                        PhoneNumber = "01000000003",
                        IsActive = true,
                        EmailConfirmed = true
                    },
                    "Secretary@123",
                    AppRoles.Secretary
                ),

                (
                    new ApplicationUser
                    {
                        Id = "202982b9-979a-46cc-ab33-c702074cb4d7",
                        FullName = "Mona Ali Hassan",
                        UserName = "mona.ali",
                        Email = "mona@hospital.com",
                        PhoneNumber = "01000000004",
                        IsActive = true,
                        EmailConfirmed = true
                    },
                    "Secretary@123",
                    AppRoles.Secretary
                ),

                (
                    new ApplicationUser
                    {
                        Id = "3332d44e-69f1-4525-a9b2-5776c0cca834",
                        FullName = "Dr:Ahmed Mohamed Hassan",
                        UserName = "ahmed.mohamed",
                        Email = "ahmed@hospital.com",
                        PhoneNumber = "01011111111",
                        IsActive = true,
                        EmailConfirmed = true
                    },
                    "Doctor@123",
                    AppRoles.Doctor
                ),

                (
                    new ApplicationUser
                    {
                        Id = "e5bb6cc8-d6df-4ae5-99ba-f4a708043854",
                        FullName = "Mohamed Ali Ibrahim",
                        UserName = "mohamed.ali",
                        Email = "mohamed@hospital.com",
                        PhoneNumber = "01022222222",
                        IsActive = true,
                        EmailConfirmed = true
                    },
                    "Patient@123",
                    AppRoles.Patient
                ),

                
                (
                    new ApplicationUser
                    {
                        Id = "0e707c05-753f-4aa2-858c-da72c1f201c1",
                        FullName = "Dr:Baha ElDin Ahmed",
                        UserName = "Baha.ahmed",
                        Email = "Baha@hospital.com",
                        PhoneNumber = "01033333333",
                        IsActive = true,
                        EmailConfirmed = true
                    },
                    "Baha@123",
                    AppRoles.Pharmacist
                ),

                (
                    new ApplicationUser
                    {
                        Id = "9b4e9a61-b436-445b-aed4-9b107423dce2",
                        FullName = "Nour Ahmed Ali",
                        UserName = "nour.ahmed",
                        Email = "nour@hospital.com",
                        PhoneNumber = "01044444444",
                        IsActive = true,
                        EmailConfirmed = true
                    },
                    "Nurse@123",
                    AppRoles.Nurse
                )
            };

            foreach (var (user, password, role) in users)
            {
                var existingUser = await userManager.FindByEmailAsync(user.Email);

                if (existingUser == null)
                {
                    var result = await userManager.CreateAsync(user, password);

                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(user, role);
                    }
                }
            }
        }
    }
}