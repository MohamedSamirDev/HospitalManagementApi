using HospitalManagement.API.Data;
using HospitalManagement.API.Models;
using HospitalManagement.API.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.API.Repository.Implementations
{
    public class MedicalRecordRepository: IMedicalRecordRepository
    {
        private readonly AppDbContext _context;
        public MedicalRecordRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<MedicalRecord>> GetAllAsync()
        {
            return await _context.MedicalRecords
                .Include(m => m.Patient)
                .Include(m => m.Doctor)
                .Include(m => m.Prescriptions)
                .OrderByDescending(m => m.Date)
                .ToListAsync();
        }

        public async Task<MedicalRecord?> GetByIdAsync(int id)
        {
            return await _context.MedicalRecords
                .Include(m => m.Patient)
                .Include(m => m.Doctor)
                .Include(m => m.Appointment)
                .Include(m => m.Prescriptions)
                    .ThenInclude(p => p.Items)
                        .ThenInclude(i => i.Medicine)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<IEnumerable<MedicalRecord>> GetByPatientAsync(int patientId)
        {
            return await _context.MedicalRecords
                .Include(m => m.Doctor)
                .Include(m => m.Prescriptions)
                    .ThenInclude(p => p.Items)
                        .ThenInclude(i => i.Medicine)
                .Where(m => m.PatientId == patientId)
                .OrderByDescending(m => m.Date)
                .ToListAsync();
        }

        public async Task<IEnumerable<MedicalRecord>> GetByDoctorAsync(int doctorId)
        {
            return await _context.MedicalRecords
                .Include(m => m.Patient)
                .Include(m => m.Prescriptions)
                .Where(m => m.DoctorId == doctorId)
                .OrderByDescending(m => m.Date)
                .ToListAsync();
        }

        public async Task<MedicalRecord> CreateAsync(MedicalRecord record)
        {
            _context.MedicalRecords.Add(record);
            await _context.SaveChangesAsync();
            return record;
        }

        public async Task<bool> UpdateAsync(MedicalRecord record)
        {
            _context.MedicalRecords.Update(record);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var record = await _context.MedicalRecords.FindAsync(id);
            if (record == null) return false;
            _context.MedicalRecords.Remove(record);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExistsAsync(int id)
            => await _context.MedicalRecords.AnyAsync(m => m.Id == id);

    }
}
