using HospitalManagement.API.Models;

namespace HospitalManagement.API.Repository.Interfaces
{
    public interface IMedicineCategoryRepository
    {
        Task<IEnumerable<MedicineCategory>> GetAllAsync();
        Task<MedicineCategory?> GetByIdAsync(int id);
        Task<MedicineCategory> CreateAsync(MedicineCategory category);
        Task<bool> UpdateAsync(MedicineCategory category);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);

    }
}
