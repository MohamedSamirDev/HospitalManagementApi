using HospitalManagement.API.Models;

namespace HospitalManagement.API.Repository.Interfaces
{
    public interface ISecretaryRepository
    {
        Task<IEnumerable<Secretary>> GetAllAsync();
        Task<Secretary?> GetByIdAsync(int id);
        Task<Secretary?> GetByUserIdAsync(string userId);  // ← مهم للـ JWT
        Task<Secretary> CreateAsync(Secretary secretary);
        Task<bool> UpdateAsync(Secretary secretary);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
