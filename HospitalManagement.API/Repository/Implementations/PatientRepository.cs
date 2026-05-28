using HospitalManagement.API.Data;
using HospitalManagement.API.Models;
using HospitalManagement.API.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.API.Repository.Implementations
{
    public class PatientRepository : IPatientRepository
    {
        private readonly AppDbContext _context;

        public PatientRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Patient>> GetAllAsync()
        {
            return
             await _context.Patients.ToListAsync();
        }

        public async Task<Patient?> GetByIdAsync(int id)
        {
            return
                 await _context.Patients.FindAsync(id);
        }

        public async Task<Patient?> GetByNationalIdAsync(string nationalId)
        {
           return await _context.Patients
                .FirstOrDefaultAsync(n=>n.NationalId== nationalId);
        }
        public async Task<Patient> CreateAsync(Patient patient)
        {
            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();
            return patient;
        }
        public async Task<bool> UpdateAsync(Patient patient)
        {
            _context.Patients.Update(patient);
            return await _context.SaveChangesAsync() > 0;
            
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var patient= await _context.Patients.FindAsync(id);
            if (patient == null) return false;
            _context.Patients.Remove(patient);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Patients.AnyAsync(d=>d.Id==id);
        }


        public async Task<bool> NationalIdExistsAsync(string nationalId)
        {
            return await _context.Patients.AnyAsync(p => p.NationalId == nationalId);
        }

    }
}
