using HospitalManagement.API.Data;
using HospitalManagement.API.Models;
using HospitalManagement.API.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.API.Repositories.Implementations
{
    public class NurseScheduleRepository : INurseScheduleRepository
    {
        private readonly AppDbContext _context;
        public NurseScheduleRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<NurseSchedule>> GetAllAsync()
            => await _context.NurseSchedules
                .Include(s => s.Room)
                .Include(s => s.Shift)
                .OrderByDescending(s => s.Date)
                .ToListAsync();

        public async Task<NurseSchedule?> GetByIdAsync(int id)
            => await _context.NurseSchedules
                .Include(s => s.Room)
                .Include(s => s.Shift)
                .FirstOrDefaultAsync(s => s.Id == id);

        // جدول ممرضة معينة
        public async Task<IEnumerable<NurseSchedule>> GetByNurseAsync(string nurseId)
            => await _context.NurseSchedules
                .Include(s => s.Room)
                .Include(s => s.Shift)
                .Where(s => s.NurseId == nurseId)
                .OrderByDescending(s => s.Date)
                .ToListAsync();

        // جداول يوم معين — مين شغال النهارده؟
        public async Task<IEnumerable<NurseSchedule>> GetByDateAsync(DateTime date)
            => await _context.NurseSchedules
                .Include(s => s.Room)
                .Include(s => s.Shift)
                .Where(s => s.Date.Date == date.Date)
                .ToListAsync();

        // الممرضات المعينة على غرفة معينة
        public async Task<IEnumerable<NurseSchedule>> GetByRoomAsync(int roomId)
            => await _context.NurseSchedules
                .Include(s => s.Shift)
                .Where(s => s.RoomId == roomId)
                .OrderByDescending(s => s.Date)
                .ToListAsync();

        public async Task<NurseSchedule> CreateAsync(NurseSchedule schedule)
        {
            _context.NurseSchedules.Add(schedule);
            await _context.SaveChangesAsync();
            return schedule;
        }

        public async Task<bool> UpdateAsync(NurseSchedule schedule)
        {
            _context.NurseSchedules.Update(schedule);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var schedule = await _context.NurseSchedules.FindAsync(id);
            if (schedule == null) return false;
            _context.NurseSchedules.Remove(schedule);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExistsAsync(int id)
            => await _context.NurseSchedules.AnyAsync(s => s.Id == id);

        // بنتحقق إن الممرضة مالهاش شفت تاني في نفس اليوم
        public async Task<bool> HasConflictAsync(string nurseId, DateTime date, int shiftId, int? excludeId)
            => await _context.NurseSchedules
                .AnyAsync(s => s.NurseId == nurseId
                            && s.Date.Date == date.Date
                            && s.ShiftId == shiftId
                            && (excludeId == null || s.Id != excludeId));
    }
}
