using HospitalManagement.API.Models;

namespace HospitalManagement.API.Repository.Interfaces
{
    public interface IMedicineRepository
    {
        Task<IEnumerable<Medicine>> GetAllAsync();
        Task<Medicine?> GetByIdAsync(int id);
        Task<IEnumerable<Medicine>> GetByCategoryAsync(int categoryId);
        Task<IEnumerable<Medicine>> GetLowStockAsync();
        Task<IEnumerable<Medicine>> GetNearExpiryAsync();
        Task<Medicine> CreateAsync(Medicine medicine);
        Task<bool> UpdateAsync(Medicine medicine);
        Task<bool> AddStockAsync(int id, int quantity);
        Task<bool> DeductStockAsync(int id, int quantity);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> HasSufficientStockAsync(int id, int quantity);

    }
}
