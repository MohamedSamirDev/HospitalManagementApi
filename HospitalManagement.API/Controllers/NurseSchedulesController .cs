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
    public class NurseSchedulesController : ControllerBase
    {
        private readonly INurseScheduleRepository _repo;
        private readonly IRoomRepository _roomRepo;
        private readonly IShiftRepository _shiftRepo;

        public NurseSchedulesController(
            INurseScheduleRepository repo,
            IRoomRepository roomRepo,
            IShiftRepository shiftRepo)
        {
            _repo = repo;
            _roomRepo = roomRepo;
            _shiftRepo = shiftRepo;
        }

        // GET: api/nurseschedules — Admin + Secretary
        [HttpGet]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary}")]
        public async Task<IActionResult> GetAll()
        {
            var schedules = await _repo.GetAllAsync();
            return Ok(schedules.Select(s => MapToResponse(s)));
        }

        // GET: api/nurseschedules/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var schedule = await _repo.GetByIdAsync(id);
            if (schedule == null) return NotFound();
            return Ok(MapToResponse(schedule));
        }

        // GET: api/nurseschedules/nurse/{nurseId} — جدول ممرضة معينة
        [HttpGet("nurse/{nurseId}")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary},{AppRoles.Nurse}")]
        public async Task<IActionResult> GetByNurse(string nurseId)
        {
            var schedules = await _repo.GetByNurseAsync(nurseId);
            return Ok(schedules.Select(s => MapToResponse(s)));
        }

        // GET: api/nurseschedules/date/2024-01-15 — جداول يوم معين
        [HttpGet("date/{date}")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary}")]
        public async Task<IActionResult> GetByDate(DateTime date)
        {
            var schedules = await _repo.GetByDateAsync(date);
            return Ok(schedules.Select(s => MapToResponse(s)));
        }

        // GET: api/nurseschedules/room/3 — ممرضات غرفة معينة
        [HttpGet("room/{roomId}")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary},{AppRoles.Nurse}")]
        public async Task<IActionResult> GetByRoom(int roomId)
        {
            var schedules = await _repo.GetByRoomAsync(roomId);
            return Ok(schedules.Select(s => MapToResponse(s)));
        }

        // POST: api/nurseschedules — Admin بس
        [HttpPost]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Create([FromBody] NurseScheduleCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (!await _roomRepo.ExistsAsync(dto.RoomId))
                return BadRequest(new { message = "الغرفة غير موجودة" });

            if (!await _shiftRepo.ExistsAsync(dto.ShiftId))
                return BadRequest(new { message = "الشفت غير موجود" });

            // بنتحقق إن الممرضة مالهاش شفت تاني في نفس اليوم
            if (await _repo.HasConflictAsync(dto.NurseId, dto.Date, dto.ShiftId, null))
                return Conflict(new { message = "الممرضة عندها شفت بالفعل في نفس اليوم" });

            var schedule = new NurseSchedule
            {
                NurseId = dto.NurseId,
                RoomId = dto.RoomId,
                ShiftId = dto.ShiftId,
                Date = dto.Date
            };

            var created = await _repo.CreateAsync(schedule);
            var createdWithDetails = await _repo.GetByIdAsync(created.Id);
            return CreatedAtAction(nameof(GetById), new { id = created.Id },
                MapToResponse(createdWithDetails!));
        }

        // PUT: api/nurseschedules/5 — Admin بس
        [HttpPut("{id}")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Update(int id, [FromBody] NurseScheduleCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var schedule = await _repo.GetByIdAsync(id);
            if (schedule == null) return NotFound();

            if (!await _roomRepo.ExistsAsync(dto.RoomId))
                return BadRequest(new { message = "الغرفة غير موجودة" });

            if (!await _shiftRepo.ExistsAsync(dto.ShiftId))
                return BadRequest(new { message = "الشفت غير موجود" });

            if (await _repo.HasConflictAsync(dto.NurseId, dto.Date, dto.ShiftId, id))
                return Conflict(new { message = "الممرضة عندها شفت بالفعل في نفس اليوم" });

            schedule.RoomId = dto.RoomId;
            schedule.ShiftId = dto.ShiftId;
            schedule.Date = dto.Date;

            await _repo.UpdateAsync(schedule);
            return NoContent();
        }

        // DELETE: api/nurseschedules/5 — Admin بس
        [HttpDelete("{id}")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }

        private static NurseScheduleResponseDto MapToResponse(NurseSchedule s) => new()
        {
            Id = s.Id,
            NurseId = s.NurseId,
            RoomId = s.RoomId,
            RoomNumber = s.Room?.RoomNumber ?? string.Empty,
            RoomType = s.Room?.Type.ToString() ?? string.Empty,
            ShiftId = s.ShiftId,
            ShiftName = s.Shift?.Name ?? string.Empty,
            ShiftStartTime = s.Shift?.StartTime.ToString(@"hh\:mm") ?? string.Empty,
            ShiftEndTime = s.Shift?.EndTime.ToString(@"hh\:mm") ?? string.Empty,
            Date = s.Date
        };

    }
}
