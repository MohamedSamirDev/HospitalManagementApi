using HospitalManagement.API.Enums;
using HospitalManagement.API.Models;

namespace HospitalManagement.API.Repository.Interfaces
{
    public interface IBedRepository
    {
        Task<IEnumerable<Bed>> GetAllAsync();
        Task<Bed?> GetByIdAsync(int id);
        Task<Bed> CreateAsync(Bed entity);
        Task<bool> UpdateStatusAsync(int id,BedStatus status);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Bed>> GetByRoomAsync(int roomId);
        Task<IEnumerable<Bed>> GetAvailableBedsAsync();
        Task<IEnumerable<Bed>> GetAvailableBedsByRoomAsync(int roomId);
        Task<bool> ExistsAsync(int id);
    }
}
