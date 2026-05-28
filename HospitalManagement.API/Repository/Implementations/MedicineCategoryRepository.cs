using HospitalManagement.API.Data;
using HospitalManagement.API.Models;
using HospitalManagement.API.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.API.Repository.Implementations
{
    public class MedicineCategoryRepository: IMedicineCategoryRepository
    {
        private readonly AppDbContext _context;
        public MedicineCategoryRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<MedicineCategory>> GetAllAsync()
            => await _context.MedicineCategories
                .Include(c => c.Medicines)
                .ToListAsync();

        public async Task<MedicineCategory?> GetByIdAsync(int id)
            => await _context.MedicineCategories
                .Include(c => c.Medicines)
                .FirstOrDefaultAsync(c => c.Id == id);

        public async Task<MedicineCategory> CreateAsync(MedicineCategory category)
        {
            _context.MedicineCategories.Add(category);
            await _context.SaveChangesAsync();
            return category;
        }

        public async Task<bool> UpdateAsync(MedicineCategory category)
        {
            _context.MedicineCategories.Update(category);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _context.MedicineCategories.FindAsync(id);
            if (category == null) return false;
            _context.MedicineCategories.Remove(category);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExistsAsync(int id)
            => await _context.MedicineCategories.AnyAsync(c => c.Id == id);
    }

}

