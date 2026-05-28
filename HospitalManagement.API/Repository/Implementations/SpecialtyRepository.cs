using HospitalManagement.API.Data;
using HospitalManagement.API.Models;
using HospitalManagement.API.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.API.Repository.Implementations
{
    public class SpecialtyRepository : ISpecialtyRepository
    {
        private readonly AppDbContext _context;

        public SpecialtyRepository(AppDbContext context) 
        {
            _context = context;
        }
        public async Task<IEnumerable<Specialty>> GetAllAsync()
        {
          return
                await _context.Specialties.
                 Include(d => d.Doctors)
                 .ToListAsync();
        }

        public async Task<Specialty?> GetByIdAsync(int id)
        {
            return
                  await _context.Specialties
                  .Include(d => d.Doctors)
                  .FirstOrDefaultAsync(d => d.Id == id);
        }
        public async Task<Specialty> CreateAsync(Specialty specialty)
        {
            _context.Specialties.Add(specialty);
            await _context.SaveChangesAsync();
            return specialty;
        }
        public async Task<bool> UpdateAsync( Specialty specialty)
        {
         
             _context.Specialties.Update(specialty);
            return await _context.SaveChangesAsync() > 0;//True=>1,False=>0

        }

        public async Task<bool> DeleteAsync(int id)
        {
            var specialty = await _context.Specialties.FindAsync(id);
            if (specialty == null) return false;
            _context.Specialties.Remove(specialty);                                                     
            return await _context.SaveChangesAsync() > 0;//True=>1,False=>0
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Specialties.AnyAsync(s => s.Id == id);
        }


    }
}
