using HospitalManagement.API.Models;

namespace HospitalManagement.API.Repository.Interfaces
{
    public interface IDoctorScheduleRepository
    {
        Task<IEnumerable<DoctorSchedule>> GetAllAsync();
        Task<DoctorSchedule?> GetByIdAsync(int id);
        Task<IEnumerable<DoctorSchedule>> GetByDoctorAsync(int doctorId);
        Task<IEnumerable<DoctorSchedule>> GetByDayAsync(string dayOfWeek);
        Task<DoctorSchedule> CreateAsync(DoctorSchedule schedule);
        Task<bool> UpdateAsync(DoctorSchedule schedule);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> HasConflictAsync(int doctorId, string dayOfWeek, int shiftId, int? excludeId);

    }
}
