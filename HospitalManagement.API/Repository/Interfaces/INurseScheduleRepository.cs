using HospitalManagement.API.Models;

namespace HospitalManagement.API.Repository.Interfaces
{
    public interface INurseScheduleRepository
    {
        Task<IEnumerable<NurseSchedule>> GetAllAsync();
        Task<NurseSchedule?> GetByIdAsync(int id);
        Task<IEnumerable<NurseSchedule>> GetByNurseAsync(string nurseId);
        Task<IEnumerable<NurseSchedule>> GetByDateAsync(DateTime date);
        Task<IEnumerable<NurseSchedule>> GetByRoomAsync(int roomId);
        Task<NurseSchedule> CreateAsync(NurseSchedule schedule);
        Task<bool> UpdateAsync(NurseSchedule schedule);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> HasConflictAsync(string nurseId, DateTime date, int shiftId, int? excludeId);
    }

}

