using HospitalManagement.API.DTOs.Room;
using HospitalManagement.API.Enums;
using HospitalManagement.API.Models;
using HospitalManagement.API.Models.Identity;
using HospitalManagement.API.Repository.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net.WebSockets;

namespace HospitalManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RoomController : ControllerBase
    {
        private readonly IRoomRepository _repo;

        public RoomController(IRoomRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        [Authorize(Roles =$"{AppRoles.Admin},{AppRoles.Secretary}")]
        public async Task<IActionResult> GetAll()
        {
           var AllRooms= await _repo.GetAllAsync();
            return Ok(AllRooms.Select(r => MapToResponse(r)));
        }

        [HttpGet("{id}")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary}")]
        public async Task<IActionResult> GetById(int id)
        {
            var room=await _repo.GetByIdAsync(id);
            if (room == null) return NotFound();
            return Ok(MapToResponse(room));
        }

        [HttpGet("type/{type}")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary}")]
        public async Task<IActionResult> GetByType(RoomType type)
        {
           var RoomType= await _repo.GetByTypeAsync(type);
            if(RoomType==null) return NotFound();

          return  Ok(RoomType.Select(r=>MapToResponse(r)));
        }

        [HttpGet("available")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary}")]
        public async Task<IActionResult> GetAvailableRooms()
        {
            var rooms = await _repo.GetAvailableRoomsAsync();
            if (!rooms.Any()) return NotFound(new {message = "All rooms are full" });

            return Ok(rooms.Select(r => MapToResponse(r)));
        }


        [HttpPost]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Create([FromBody] CreateRoomDto dto)
        {
            if(!ModelState.IsValid) return BadRequest(ModelState);
            if (await _repo.RoomNumberExistsAsync(dto.RoomNumber))
                return Conflict(new { message = "RoomNumber already exists" });

            var Room = new Room
            {
                Capacity=dto.Capacity,
                RoomNumber=dto.RoomNumber,
                Type=dto.Type,
                Floor=dto.Floor,
            };

           var created= await _repo.CreateAsync(Room);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, MapToResponse(created));


        }


        [HttpPut("{id}")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Update(int id,[FromBody] CreateRoomDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var IsExists = await _repo.GetByIdAsync(id);
            if (IsExists == null)
                return NotFound();

            if (await _repo.RoomNumberExistsAsync(dto.RoomNumber)
                   && IsExists.RoomNumber != dto.RoomNumber)
                return Conflict(new { message = "RoomNumber already exists" });

            IsExists.RoomNumber=dto.RoomNumber;
            IsExists.Type=dto.Type;
            IsExists.Floor=dto.Floor;
            IsExists.Capacity=dto.Capacity;

            await _repo.UpdateAsync(IsExists);
            return NoContent();

        }

        [HttpDelete("{id}")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }



        private static RoomResponseDto MapToResponse(Room r) => new()
        {
            Id = r.Id,
            RoomNumber = r.RoomNumber,
            Type = r.Type,
            Floor = r.Floor,
            Capacity = r.Capacity,
            TotalBeds = r.Beds.Count,
            AvailableBeds = r.Beds.Count(b => b.Status == BedStatus.Available)
        };

    }
}
