using HospitalManagement.API.Enums;
using HospitalManagement.API.Models;

namespace HospitalManagement.API.Repository.Interfaces
{
    public interface IRoomRepository
    {
        Task<IEnumerable<Room>> GetAllAsync();
        Task<Room> GetByIdAsync(int id);
        Task<IEnumerable<Room>> GetByTypeAsync(RoomType type);
        Task<IEnumerable<Room>> GetAvailableRoomsAsync();
        Task<Room> CreateAsync(Room room);
        Task<bool> UpdateAsync(Room room);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> RoomNumberExistsAsync(string roomNumber);
    }
}
