using HospitalManagement.API.Data;
using HospitalManagement.API.Models;
using HospitalManagement.API.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.API.Repository.Implementations
{
    public class MedicineRepository: IMedicineRepository
    {
        private readonly AppDbContext _context;
        public MedicineRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Medicine>> GetAllAsync()
            => await _context.Medicines
                .Include(m => m.Category)
                .ToListAsync();

        public async Task<Medicine?> GetByIdAsync(int id)
            => await _context.Medicines
                .Include(m => m.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

        public async Task<IEnumerable<Medicine>> GetByCategoryAsync(int categoryId)
            => await _context.Medicines
                .Include(m => m.Category)
                .Where(m => m.CategoryId == categoryId)
                .ToListAsync();

        // الأدوية اللي الـ Stock بتاعها أقل من 10
        public async Task<IEnumerable<Medicine>> GetLowStockAsync()
            => await _context.Medicines
                .Include(m => m.Category)
                .Where(m => m.Stock < 10)
                .ToListAsync();

        // الأدوية اللي هتنتهي في 30 يوم
        public async Task<IEnumerable<Medicine>> GetNearExpiryAsync()
            => await _context.Medicines
                .Include(m => m.Category)
                .Where(m => m.ExpiryDate <= DateTime.UtcNow.AddDays(30))
                .ToListAsync();

        public async Task<Medicine> CreateAsync(Medicine medicine)
        {
            _context.Medicines.Add(medicine);
            await _context.SaveChangesAsync();
            return medicine;
        }

        public async Task<bool> UpdateAsync(Medicine medicine)
        {
            _context.Medicines.Update(medicine);
            return await _context.SaveChangesAsync() > 0;
        }

        // إضافة مخزون جديد
        public async Task<bool> AddStockAsync(int id, int quantity)
        {
            var medicine = await _context.Medicines.FindAsync(id);
            if (medicine == null) return false;
            medicine.Stock += quantity;
            return await _context.SaveChangesAsync() > 0;
        }

        // خصم من المخزون عند الصرف
        public async Task<bool> DeductStockAsync(int id, int quantity)
        {
            var medicine = await _context.Medicines.FindAsync(id);
            if (medicine == null || medicine.Stock < quantity) return false;
            medicine.Stock -= quantity;
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var medicine = await _context.Medicines.FindAsync(id);
            if (medicine == null) return false;
            _context.Medicines.Remove(medicine);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExistsAsync(int id)
            => await _context.Medicines.AnyAsync(m => m.Id == id);

        // بنتحقق إن الـ Stock كافي قبل الصرف
        public async Task<bool> HasSufficientStockAsync(int id, int quantity)
        {
            var medicine = await _context.Medicines.FindAsync(id);
            return medicine != null && medicine.Stock >= quantity;
        }
    }

}

