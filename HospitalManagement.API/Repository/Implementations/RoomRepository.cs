using HospitalManagement.API.Data;
using HospitalManagement.API.Enums;
using HospitalManagement.API.Models;
using HospitalManagement.API.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.API.Repository.Implementations
{
    public class RoomRepository : IRoomRepository
    {
        private readonly AppDbContext _context;

        public RoomRepository(AppDbContext context)
        {
           _context = context;
        }
        public async Task<IEnumerable<Room>> GetAllAsync()
        {
            return
                  await _context.Rooms
                  .Include(p => p.Beds)
                  .ToListAsync();
        }

        public async Task<Room?> GetByIdAsync(int id)
        {
            return
                   await _context.Rooms
                   .Include(p => p.Beds)
                   .FirstOrDefaultAsync(p=>p.Id== id);
        }
        public async Task<IEnumerable<Room>> GetByTypeAsync(RoomType type)
        {
            return
                await _context.Rooms
                .Where(p => p.Type == type)
                .Include(p => p.Beds)
                .ToListAsync();
                           
        }
        public async Task<IEnumerable<Room>> GetAvailableRoomsAsync()
        {
            return
                  await _context.Rooms
                  .Include(p => p.Beds)
                  .Where(p => p.Beds.Any(r => r.Status == BedStatus.Available))
                  .ToListAsync();
        }


        public async Task<Room> CreateAsync(Room room)
        {
            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();
            return room;
        }
        public async Task<bool> UpdateAsync(Room room)
        {
           var result= _context.Rooms.Update(room);
            if (result == null) return false;
           return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var room = await _context.Rooms.FindAsync(id);
            if (room == null) return false;
            _context.Rooms.Remove(room);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExistsAsync(int id) =>
         await _context.Rooms.AnyAsync(p => p.Id == id);
        
        public async Task<bool> RoomNumberExistsAsync(string roomNumber)=>
            await _context.Rooms.AnyAsync(p=>p.RoomNumber == roomNumber);
       
          
        



    }
}
