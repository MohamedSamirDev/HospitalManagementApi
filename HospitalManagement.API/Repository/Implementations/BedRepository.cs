using HospitalManagement.API.Data;
using HospitalManagement.API.Enums;
using HospitalManagement.API.Models;
using HospitalManagement.API.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.API.Repository.Implementations
{
    public class BedRepository : IBedRepository
    {
        private readonly AppDbContext _context;

        public BedRepository(AppDbContext context)=> _context = context;

        public async Task<IEnumerable<Bed>> GetAllAsync()
        {
            return
                await _context.Beds
                .Include(p => p.Room)
                .ToListAsync();
        }
        public async Task<Bed?> GetByIdAsync(int id)
        {
           return 
                await _context.Beds
                .Include(p=>p.Room)
                .FirstOrDefaultAsync(p=>p.Id == id);
        }

        public async Task<IEnumerable<Bed>> GetByRoomAsync(int roomId)
        {
            return
                await _context.Beds
                .Where(p => p.RoomId == roomId)
                .Include(p => p.Room)
                .ToListAsync();
        }
        public async Task<IEnumerable<Bed>> GetAvailableBedsAsync()
        {
            return
                await _context.Beds
                .Include(p => p.Room)
                .Where(P => P.Status == BedStatus.Available)
                .ToListAsync();
            
        }

        public async Task<IEnumerable<Bed>> GetAvailableBedsByRoomAsync(int roomId)
        {
            return
                await _context.Beds
                .Include(p => p.Room)
                .Where(p => p.RoomId == roomId && p.Status == BedStatus.Available)
                .ToListAsync();
                
        }


        public async Task<Bed> CreateAsync(Bed entity)
        {
            _context.Beds.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

      public async  Task<bool> UpdateStatusAsync(int id, BedStatus status)
      {
            var bed = await _context.Beds.FindAsync(id);
            if (bed == null) return false;

            bed.Status= status;
            return await _context.SaveChangesAsync() > 0;

      }
        
        public async Task<bool> DeleteAsync(int id)
        {
            var bed=await _context.Beds.FindAsync(id);
            if (bed == null) return false;
            _context.Beds.Remove(bed);
            return await _context.SaveChangesAsync() > 0;

        }

        public async Task<bool> ExistsAsync(int id) 
            =>  await _context.Beds.AnyAsync(p=>p.Id == id);       
           
      



    }
}
