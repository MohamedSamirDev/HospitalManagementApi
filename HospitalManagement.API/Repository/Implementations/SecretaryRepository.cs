using HospitalManagement.API.Data;
using HospitalManagement.API.Models;
using HospitalManagement.API.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.API.Repository.Implementations
{
    public class SecretaryRepository : ISecretaryRepository
    {
        private readonly AppDbContext _context;
        public SecretaryRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Secretary>> GetAllAsync()
        {
            return await _context.Secretaries
                .Include(s => s.User)
                .Include(s => s.AssignedDoctor)
                .ToListAsync();
        }

        public async Task<Secretary?> GetByIdAsync(int id)
        {
            return await _context.Secretaries
                .Include(s => s.User)
                .Include(s => s.AssignedDoctor)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        // بنجيب السكرتيرة عن طريق الـ UserId من الـ JWT
        public async Task<Secretary?> GetByUserIdAsync(string userId)
        {
            return await _context.Secretaries
                .Include(s => s.User)
                .Include(s => s.AssignedDoctor)
                .FirstOrDefaultAsync(s => s.UserId == userId);
        }

        public async Task<Secretary> CreateAsync(Secretary secretary)
        {
            _context.Secretaries.Add(secretary);
            await _context.SaveChangesAsync();
            return secretary;
        }

        public async Task<bool> UpdateAsync(Secretary secretary)
        {
            _context.Secretaries.Update(secretary);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var secretary = await _context.Secretaries.FindAsync(id);
            if (secretary == null) return false;
            _context.Secretaries.Remove(secretary);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Secretaries.AnyAsync(s => s.Id == id);
        }
    }
}

