using HospitalManagement.API.Data;
using HospitalManagement.API.Enums;
using HospitalManagement.API.Models;
using HospitalManagement.API.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.API.Repository.Implementations
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly AppDbContext _context;

        public AppointmentRepository(AppDbContext context)
        {
           _context = context;
        }

        public async Task<IEnumerable<Appointment>> GetAllAsync()
        {
            return
                  await _context.Appointments
                  .Include(p => p.Patient)
                  .Include(p => p.Doctor).ThenInclude(a=>a.Specialty)
                  .Include(p=>p.Secretary)
                .OrderByDescending(p => p.Date)
                 .ThenByDescending(p => p.Time)//احدث تاريخ
                  .ToListAsync();
        }

        public async Task<Appointment?> GetByIdAsync(int id)
        {
            return
                 await _context.Appointments
                  .Include(p => p.Patient)
                  .Include(p => p.Doctor).ThenInclude(a => a.Specialty)
                  .Include(p => p.Secretary)          
                  .FirstOrDefaultAsync(p => p.Id == id);
        }
        public async Task<IEnumerable<Appointment>> GetByPatientAsync(int patientId)
        {
            return
                 await _context.Appointments
                 .Where(p => p.PatientId == patientId)
                 .Include(p => p.Patient)
                 .Include(p => p.Doctor).ThenInclude(a => a.Specialty)
                 .Include(p => p.Secretary)
                 .OrderByDescending(p => p.Date)
                 .ThenByDescending(p => p.Time)
                 .ToListAsync();

        }

        public async Task<IEnumerable<Appointment>> GetByDoctorAsync(int doctorId)
        {
            return
                await _context.Appointments
                .Where(p => p.DoctorId == doctorId)
                .Include(p => p.Doctor).ThenInclude(a => a.Specialty)
                .Include(p => p.Patient)
                .Include(p => p.Secretary)
                .OrderByDescending(p => p.Date)
                .ThenByDescending(p => p.Time)
                .ToListAsync();
        }
        public async Task<IEnumerable<Appointment>> GetByDateAsync(DateTime date)
        {
            return
                await _context.Appointments
                .Where(p=>p.Date.Date==date.Date)
                .Include(p => p.Doctor).ThenInclude(a => a.Specialty)
                .Include(p => p.Patient)
                .Include(p => p.Secretary)
                .OrderByDescending(p => p.Date)
                .ThenByDescending(p => p.Time)
                .ToListAsync();
        }


        public async Task<Appointment> CreateAsync(Appointment appointment)
        {
             _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();
            return appointment;
        }

        public async Task<bool> UpdateStatusAsync(int id, AppointmentStatus status)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null) return false;

            appointment.Status = status;
            return await _context.SaveChangesAsync() > 0;
        }
        public async Task<bool> DeleteAsync(int id)
        {
          var appointment=  _context.Appointments.Find(id);
            if (appointment == null) return false;
             _context.Appointments.Remove(appointment);
         return await _context.SaveChangesAsync() > 0;
            
        }
        public async Task<bool> HasConflictAsync(int doctorId, DateTime date, TimeSpan time, int? excludeId = null)
        {
            return
                  await _context.Appointments
                  .Where
                  (
                   p =>
                      p.DoctorId == doctorId
                      && p.Date.Date == date.Date
                      && p.Time == time
                      && p.Status != AppointmentStatus.Cancelled
                      && (excludeId == null || p.Id != excludeId)
                  ).AnyAsync();
        }

    }
}
