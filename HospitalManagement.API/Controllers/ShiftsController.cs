using HospitalManagement.API.DTOs.Shift;
using HospitalManagement.API.Models;
using HospitalManagement.API.Models.Identity;
using HospitalManagement.API.Repository.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShiftsController : ControllerBase
    {
        private readonly IShiftRepository _repo;
        public ShiftsController(IShiftRepository repo) => _repo = repo;

        // GET: api/shifts
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var shifts = await _repo.GetAllAsync();
            return Ok(shifts.Select(s => MapToResponse(s)));
        }

        // GET: api/shifts/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var shift = await _repo.GetByIdAsync(id);
            if (shift == null) return NotFound();
            return Ok(MapToResponse(shift));
        }

        // POST: api/shifts — Admin بس
        [HttpPost]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Create([FromBody] ShiftCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var shift = new Shift
            {
                Name = dto.Name,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime
            };
            var created = await _repo.CreateAsync(shift);
            return CreatedAtAction(nameof(GetById), new { id = created.Id },
                MapToResponse(created));
        }

        // PUT: api/shifts/5 — Admin بس
        [HttpPut("{id}")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Update(int id, [FromBody] ShiftCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var shift = await _repo.GetByIdAsync(id);
            if (shift == null) return NotFound();
            shift.Name = dto.Name;
            shift.StartTime = dto.StartTime;
            shift.EndTime = dto.EndTime;
            await _repo.UpdateAsync(shift);
            return NoContent();
        }

        // DELETE: api/shifts/5 — Admin بس
        [HttpDelete("{id}")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }

        private static ShiftResponseDto MapToResponse(Shift s) => new()
        {
            Id = s.Id,
            Name = s.Name,
            StartTime = s.StartTime.ToString(@"hh\:mm"),
            EndTime = s.EndTime.ToString(@"hh\:mm")
        };

    }
}
