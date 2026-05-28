using HospitalManagement.API.DTOs.Auth;
using HospitalManagement.API.Helpers;
using HospitalManagement.API.Models.Identity;
using HospitalManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace HospitalManagement.API.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly JWTHelper _jWTHelper;

        public AuthService(
            UserManager<ApplicationUser>userManager,
            RoleManager<IdentityRole> roleManager,
            JWTHelper jWTHelper) 
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _jWTHelper = jWTHelper;
        }

        public async Task<AuthResponseDto?> RegisterAsync(RegisterDto dto)
        {
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null) return null;

            var user = new ApplicationUser
            {
                FullName = dto.FullName,
                Email = dto.Email,
                UserName = dto.Email,
                PhoneNumber = dto.PhoneNumber,
            };

            var result = await _userManager.CreateAsync(user, dto.Password);//ApplicationUser مفيهوش password
            if (!result.Succeeded) return null;

            var role = dto.Role ?? AppRoles.Patient;

            if (!await _roleManager.RoleExistsAsync(role))
                await _roleManager.CreateAsync(new IdentityRole(role));

            await _userManager.AddToRoleAsync(user,role);

            var roles = await _userManager.GetRolesAsync(user);
            var token = _jWTHelper.GenerateToken(user, roles);

            return new AuthResponseDto
            {
                Token = token,
                Email = user.Email!,
                FullName = user.FullName,
                Role = role,
                Expiration = DateTime.UtcNow.AddDays(7)
            };
        }

        public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null || !user.IsActive) return null;

            // بنتحقق من الـ Password
            var isValid = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!isValid) return null;

            var roles = await _userManager.GetRolesAsync(user);
            var token = _jWTHelper.GenerateToken(user, roles);

            return new AuthResponseDto
            {
                Token = token,
                Email = user.Email!,
                FullName = user.FullName,
                Role = roles.FirstOrDefault() ?? string.Empty,
                Expiration = DateTime.UtcNow.AddDays(7)
            };
        }
    }
}

        
       
    

