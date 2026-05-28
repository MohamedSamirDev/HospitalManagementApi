using HospitalManagement.API.Data;
using HospitalManagement.API.Models;
using HospitalManagement.API.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.API.Repository.Implementations
{
    public class DoctorScheduleRepository: IDoctorScheduleRepository
    {
        private readonly AppDbContext _context;
        public DoctorScheduleRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<DoctorSchedule>> GetAllAsync()
            => await _context.DoctorSchedules
                .Include(s => s.Doctor).ThenInclude(d => d.Specialty)
                .Include(s => s.Shift)
                .ToListAsync();

        public async Task<DoctorSchedule?> GetByIdAsync(int id)
            => await _context.DoctorSchedules
                .Include(s => s.Doctor).ThenInclude(d => d.Specialty)
                .Include(s => s.Shift)
                .FirstOrDefaultAsync(s => s.Id == id);

        // جدول دكتور معين
        public async Task<IEnumerable<DoctorSchedule>> GetByDoctorAsync(int doctorId)
            => await _context.DoctorSchedules
                .Include(s => s.Shift)
                .Where(s => s.DoctorId == doctorId)
                .OrderBy(s => s.DayOfWeek)
                .ToListAsync();

        // كل الدكاترة المتاحين في يوم معين
        public async Task<IEnumerable<DoctorSchedule>> GetByDayAsync(string dayOfWeek)
            => await _context.DoctorSchedules
                .Include(s => s.Doctor).ThenInclude(d => d.Specialty)
                .Include(s => s.Shift)
                .Where(s => s.DayOfWeek == dayOfWeek && s.IsAvailable)
                .ToListAsync();

        public async Task<DoctorSchedule> CreateAsync(DoctorSchedule schedule)
        {
            _context.DoctorSchedules.Add(schedule);
            await _context.SaveChangesAsync();
            return schedule;
        }

        public async Task<bool> UpdateAsync(DoctorSchedule schedule)
        {
            _context.DoctorSchedules.Update(schedule);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var schedule = await _context.DoctorSchedules.FindAsync(id);
            if (schedule == null) return false;
            _context.DoctorSchedules.Remove(schedule);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExistsAsync(int id)
            => await _context.DoctorSchedules.AnyAsync(s => s.Id == id);

        // بنتحقق إن الدكتور مالوش جدول تاني في نفس اليوم والشفت
        public async Task<bool> HasConflictAsync(int doctorId, string dayOfWeek, int shiftId, int? excludeId)
            => await _context.DoctorSchedules
                .AnyAsync(s => s.DoctorId == doctorId
                            && s.DayOfWeek == dayOfWeek
                            && s.ShiftId == shiftId
                            && (excludeId == null || s.Id != excludeId));
    }

}

