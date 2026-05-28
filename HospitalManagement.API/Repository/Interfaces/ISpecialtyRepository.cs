using HospitalManagement.API.Models;

namespace HospitalManagement.API.Repository.Interfaces
{
    public interface ISpecialtyRepository
    {
        Task<IEnumerable<Specialty>> GetAllAsync();
        Task<Specialty> GetByIdAsync(int id);

        Task<Specialty> CreateAsync(Specialty specialty);

        Task<bool> UpdateAsync(Specialty specialty);

        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
