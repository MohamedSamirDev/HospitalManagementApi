using HospitalManagement.API.Data;
using HospitalManagement.API.Models;
using HospitalManagement.API.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.API.Repository.Implementations
{
    public class ShiftRepository : IShiftRepository
    {
        private readonly AppDbContext _context;
        public ShiftRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Shift>> GetAllAsync()
            => await _context.Shifts.ToListAsync();

        public async Task<Shift?> GetByIdAsync(int id)
            => await _context.Shifts.FirstOrDefaultAsync(s => s.Id == id);

        public async Task<Shift> CreateAsync(Shift shift)
        {
            _context.Shifts.Add(shift);
            await _context.SaveChangesAsync();
            return shift;
        }

        public async Task<bool> UpdateAsync(Shift shift)
        {
            _context.Shifts.Update(shift);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var shift = await _context.Shifts.FindAsync(id);
            if (shift == null) return false;
            _context.Shifts.Remove(shift);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExistsAsync(int id)
            => await _context.Shifts.AnyAsync(s => s.Id == id);
    }

}

