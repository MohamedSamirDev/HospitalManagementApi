using HospitalManagement.API.DTOs.Bed;
using HospitalManagement.API.Enums;
using HospitalManagement.API.Models;
using HospitalManagement.API.Models.Identity;
using HospitalManagement.API.Repository.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace HospitalManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BedController : ControllerBase
    {
      
        private readonly IBedRepository _bedRepository;
        private readonly IRoomRepository _roomRepository;

        public BedController(IBedRepository bedRepository,IRoomRepository roomRepository)
        {   
            _bedRepository = bedRepository;
            _roomRepository = roomRepository;
        }

        [HttpGet]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary}")]
        public async Task<IActionResult> GetAll()
        {
           var beds= await _bedRepository.GetAllAsync();
            return Ok(beds.Select(b=>MapToResponse(b)));
        }

        [HttpGet("{id}")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary}")]
        public async Task<IActionResult> GetById(int id)
        {
           var beds= await _bedRepository.GetByIdAsync(id);
            if (beds == null) return NotFound();
            return Ok(MapToResponse(beds));
        }

        [HttpGet("room/{roomid}")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary}")]
        public async Task<IActionResult> GetByRoom(int roomId)
        {
          var room= await _bedRepository.GetByRoomAsync(roomId);
            if(room == null) return NotFound();

            return Ok(room.Select(p => MapToResponse(p)));
        }

        [HttpGet("available")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary}")]
        public async Task<IActionResult> Getavailable()
        {
          var room= await _bedRepository.GetAvailableBedsAsync();
            if(room == null) return NotFound();
            return Ok(room.Select(p => MapToResponse(p)));
        }


        [HttpPost]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Create([FromBody] CreateBedDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var isExists = await _roomRepository.ExistsAsync(dto.RoomId);

            if (!isExists)
                return BadRequest(new { message = "The room does not exist" });

            var bed = new Bed
            {
                BedNumber = dto.BedNumber,
                RoomId = dto.RoomId,
                Status = BedStatus.Available
            };

            var created = await _bedRepository.CreateAsync(bed);

            var createdWithDetails = await _bedRepository.GetByIdAsync(created.Id);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                MapToResponse(createdWithDetails!)
            );
        }
        [HttpPatch("{id}/status")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateBedDto dto)
        {
            var bed = await _bedRepository.GetByIdAsync(id);
            if (bed == null) return NotFound();

            // منسمحش يتغير لـ Available أو Occupied يدوياً — ده بيحصل تلقائياً
            if (dto.Status != BedStatus.Maintenance)
                return BadRequest(new { message = "Only manual status changes to Maintenance are allowed" });

            await _bedRepository.UpdateStatusAsync(id, dto.Status);
            return NoContent();
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _bedRepository.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }


        private static BedResponseDto MapToResponse(Bed b) => new()
        {
            Id=b.Id,
            BedNumber=b.BedNumber,
            Status=b.Status.ToString(),
            RoomId=b.RoomId,
            RoomNumber=b.Room.RoomNumber,
            RoomType=b.Room.Type.ToString()

        };
       

    }
}
