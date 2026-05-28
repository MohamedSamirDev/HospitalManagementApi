using HospitalManagement.API.Data;
using HospitalManagement.API.Models;
using HospitalManagement.API.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.API.Repository.Implementations
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly AppDbContext _context;

        public DoctorRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Doctor>> GetAllAsync()
        {
            return
            await _context.Doctors
                .Include(p => p.Specialty)
                .ToListAsync();
        }

        public async Task<Doctor?> GetByIdAsync(int id)
        {
           return
                await _context.Doctors
                .Include(p=>p.Specialty)
                .FirstOrDefaultAsync(p=>p.Id == id);
        }

        public async Task<IEnumerable<Doctor>> GetBySpecialtyAsync(int specialtyId)
        {
            return
                await _context.Doctors
                .Include(p => p.Specialty)
                .Where(p => p.SpecialtyId == specialtyId && p.IsAvailable)
                .ToListAsync();
        }
        public async Task<Doctor> CreateAsync(Doctor doctor)
        {
           _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();
            return doctor;
        }

        public async Task<bool> UpdateAsync(Doctor doctor)
        {
            _context.Doctors.Update(doctor);
            return await _context.SaveChangesAsync() > 0;
          

        }
        public async Task<bool> DeleteAsync(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null) return false;
            _context.Doctors.Remove(doctor);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Doctors.AnyAsync(p => p.Id == id);
        }


    }
}
