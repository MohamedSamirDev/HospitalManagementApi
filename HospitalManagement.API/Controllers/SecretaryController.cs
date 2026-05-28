using HospitalManagement.API.DTOs.Secretary;
using HospitalManagement.API.Models;
using HospitalManagement.API.Models.Identity;
using HospitalManagement.API.Repository.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = AppRoles.Admin)]
    public class SecretaryController : ControllerBase
    {
        private readonly ISecretaryRepository _repo;
        private readonly UserManager<ApplicationUser> _userManager;

        public SecretaryController(
            ISecretaryRepository repo,
            UserManager<ApplicationUser> userManager)
        {
            _repo = repo;
            _userManager = userManager;
        }

        // GET: api/secretary
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var secretaries = await _repo.GetAllAsync();
            return Ok(secretaries.Select(s => MapToResponse(s)));
        }

        // GET: api/secretary/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var secretary = await _repo.GetByIdAsync(id);
            if (secretary == null) return NotFound();
            return Ok(MapToResponse(secretary));
        }

        // POST: api/secretary
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SecretaryCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var user = new ApplicationUser
            {
                FullName = dto.FullName,
                UserName = dto.Email,
                Email = dto.Email,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            await _userManager.AddToRoleAsync(user, AppRoles.Secretary);

            var secretary = new Secretary
            {
                UserId = user.Id,
                FullName = dto.FullName,
                Phone = dto.Phone,
                Shift = dto.Shift,
                AssignedDoctorId = dto.AssignedDoctorId,
                HireDate = dto.HireDate,
                IsActive = true
            };

            var created = await _repo.CreateAsync(secretary);
            var createdWithDetails = await _repo.GetByIdAsync(created.Id);
            return CreatedAtAction(nameof(GetById), new { id = created.Id },
                MapToResponse(createdWithDetails!));
        }

        // PUT: api/secretary/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SecretaryUpdateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var secretary = await _repo.GetByIdAsync(id);
            if (secretary == null) return NotFound();

            secretary.Phone = dto.Phone;
            secretary.Shift = dto.Shift;
            secretary.AssignedDoctorId = dto.AssignedDoctorId;
            secretary.IsActive = dto.IsActive;

            var user = await _userManager.FindByIdAsync(secretary.UserId);
            if (user != null)
            {
                user.IsActive = dto.IsActive;
                await _userManager.UpdateAsync(user);
            }

            var updated = await _repo.UpdateAsync(secretary);
            if (!updated) return BadRequest();
            return NoContent();
        }

        // DELETE: api/secretary/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var secretary = await _repo.GetByIdAsync(id);
            if (secretary == null) return NotFound();

            var user = await _userManager.FindByIdAsync(secretary.UserId);
            if (user != null)
                await _userManager.DeleteAsync(user);

            return NoContent();
        }

        private static SecretaryResponseDto MapToResponse(Secretary s) => new()
        {
            Id = s.Id,
            UserId = s.UserId,
            FullName = s.FullName,
            Email = s.User?.Email ?? string.Empty,
            Phone = s.Phone,
            Shift = s.Shift.ToString(),
            AssignedDoctorId = s.AssignedDoctorId,
            AssignedDoctorName = s.AssignedDoctor?.FullName,
            HireDate = s.HireDate,
            IsActive = s.IsActive
        };
    }
}
