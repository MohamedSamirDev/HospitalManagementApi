using HospitalManagement.API.Data;
using HospitalManagement.API.Enums;
using HospitalManagement.API.Models;
using HospitalManagement.API.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.API.Repository.Implementations
{
    public class PharmacyDispenseRepository: IPharmacyDispenseRepository
    {
        private readonly AppDbContext _context;
        public PharmacyDispenseRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<PharmacyDispense>> GetAllAsync()
            => await _context.PharmacyDispenses
                .Include(d => d.Prescription)
                    .ThenInclude(p => p.Patient)
                .Include(d => d.Prescription)
                    .ThenInclude(p => p.Doctor)
                .Include(d => d.Prescription)
                    .ThenInclude(p => p.Items)
                        .ThenInclude(i => i.Medicine)
                .OrderByDescending(d => d.DispenseDate)
                .ToListAsync();

        public async Task<PharmacyDispense?> GetByIdAsync(int id)
            => await _context.PharmacyDispenses
                .Include(d => d.Prescription)
                    .ThenInclude(p => p.Patient)
                .Include(d => d.Prescription)
                    .ThenInclude(p => p.Doctor)
                .Include(d => d.Prescription)
                    .ThenInclude(p => p.Items)
                        .ThenInclude(i => i.Medicine)
                .FirstOrDefaultAsync(d => d.Id == id);

        public async Task<PharmacyDispense?> GetByPrescriptionAsync(int prescriptionId)
            => await _context.PharmacyDispenses
                .FirstOrDefaultAsync(d => d.PrescriptionId == prescriptionId);

        public async Task<PharmacyDispense> CreateAsync(PharmacyDispense dispense)
        {
            _context.PharmacyDispenses.Add(dispense);
            await _context.SaveChangesAsync();
            return dispense;
        }

        public async Task<bool> UpdateAsync(PharmacyDispense dispense)
        {
            _context.PharmacyDispenses.Update(dispense);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExistsAsync(int id)
            => await _context.PharmacyDispenses.AnyAsync(d => d.Id == id);

        // بنتحقق إن الوصفة مش اتصرفت قبل كده
        public async Task<bool> PrescriptionAlreadyDispensedAsync(int prescriptionId)
            => await _context.PharmacyDispenses
                .AnyAsync(d => d.PrescriptionId == prescriptionId
                            && d.Status == DispenseStatus.Dispensed);

    }
}
