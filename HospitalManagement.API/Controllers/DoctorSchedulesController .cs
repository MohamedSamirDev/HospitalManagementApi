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
    public class DoctorSchedulesController : ControllerBase
    {
        private readonly IDoctorScheduleRepository _repo;
        private readonly IDoctorRepository _doctorRepo;
        private readonly IShiftRepository _shiftRepo;

        public DoctorSchedulesController(
            IDoctorScheduleRepository repo,
            IDoctorRepository doctorRepo,
            IShiftRepository shiftRepo)
        {
            _repo = repo;
            _doctorRepo = doctorRepo;
            _shiftRepo = shiftRepo;
        }

        // GET: api/doctorschedules — Admin + Secretary
        [HttpGet]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary}")]
        public async Task<IActionResult> GetAll()
        {
            var schedules = await _repo.GetAllAsync();
            return Ok(schedules.Select(s => MapToResponse(s)));
        }

        // GET: api/doctorschedules/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var schedule = await _repo.GetByIdAsync(id);
            if (schedule == null) return NotFound();
            return Ok(MapToResponse(schedule));
        }

        // GET: api/doctorschedules/doctor/3 — جدول دكتور معين
        [HttpGet("doctor/{doctorId}")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary},{AppRoles.Doctor}")]
        public async Task<IActionResult> GetByDoctor(int doctorId)
        {
            var schedules = await _repo.GetByDoctorAsync(doctorId);
            return Ok(schedules.Select(s => MapToResponse(s)));
        }

        // GET: api/doctorschedules/day/Saturday — دكاترة متاحين في يوم معين
        [HttpGet("day/{dayOfWeek}")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary}")]
        public async Task<IActionResult> GetByDay(string dayOfWeek)
        {
            var schedules = await _repo.GetByDayAsync(dayOfWeek);
            return Ok(schedules.Select(s => MapToResponse(s)));
        }

        // POST: api/doctorschedules — Admin بس
        [HttpPost]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Create([FromBody] DoctorScheduleCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (!await _doctorRepo.ExistsAsync(dto.DoctorId))
                return BadRequest(new { message = "الدكتور غير موجود" });

            if (!await _shiftRepo.ExistsAsync(dto.ShiftId))
                return BadRequest(new { message = "الشفت غير موجود" });

            // بنتحقق إن الدكتور مالوش جدول تاني في نفس اليوم والشفت
            if (await _repo.HasConflictAsync(dto.DoctorId, dto.DayOfWeek, dto.ShiftId, null))
                return Conflict(new { message = "الدكتور عنده جدول بالفعل في نفس اليوم والشفت" });

            var schedule = new DoctorSchedule
            {
                DoctorId = dto.DoctorId,
                ShiftId = dto.ShiftId,
                DayOfWeek = dto.DayOfWeek,
                IsAvailable = dto.IsAvailable
            };

            var created = await _repo.CreateAsync(schedule);
            var createdWithDetails = await _repo.GetByIdAsync(created.Id);
            return CreatedAtAction(nameof(GetById), new { id = created.Id },
                MapToResponse(createdWithDetails!));
        }

        // PUT: api/doctorschedules/5 — Admin بس
        [HttpPut("{id}")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Update(int id, [FromBody] DoctorScheduleCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var schedule = await _repo.GetByIdAsync(id);
            if (schedule == null) return NotFound();

            if (!await _shiftRepo.ExistsAsync(dto.ShiftId))
                return BadRequest(new { message = "الشفت غير موجود" });

            if (await _repo.HasConflictAsync(dto.DoctorId, dto.DayOfWeek, dto.ShiftId, id))
                return Conflict(new { message = "الدكتور عنده جدول بالفعل في نفس اليوم والشفت" });

            schedule.ShiftId = dto.ShiftId;
            schedule.DayOfWeek = dto.DayOfWeek;
            schedule.IsAvailable = dto.IsAvailable;

            await _repo.UpdateAsync(schedule);
            return NoContent();
        }

        // DELETE: api/doctorschedules/5 — Admin بس
        [HttpDelete("{id}")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }

        private static DoctorScheduleResponseDto MapToResponse(DoctorSchedule s) => new()
        {
            Id = s.Id,
            DoctorId = s.DoctorId,
            DoctorName = s.Doctor?.FullName ?? string.Empty,
            DoctorSpecialty = s.Doctor?.Specialty?.Name ?? string.Empty,
            ShiftId = s.ShiftId,
            ShiftName = s.Shift?.Name ?? string.Empty,
            ShiftStartTime = s.Shift?.StartTime.ToString(@"hh\:mm") ?? string.Empty,
            ShiftEndTime = s.Shift?.EndTime.ToString(@"hh\:mm") ?? string.Empty,
            DayOfWeek = s.DayOfWeek,
            IsAvailable = s.IsAvailable
        };

    }
}
