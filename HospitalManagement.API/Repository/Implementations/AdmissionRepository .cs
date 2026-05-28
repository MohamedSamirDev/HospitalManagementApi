using HospitalManagement.API.Data;
using HospitalManagement.API.Enums;
using HospitalManagement.API.Models;
using HospitalManagement.API.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.API.Repository.Implementations
{
    public class AdmissionRepository : IAdmissionRepository
    {
        private readonly AppDbContext _context;
        public AdmissionRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<PatientAdmission>> GetAllAsync()
        {
            return await _context.PatientAdmissions
                .Include(a => a.Patient)
                .Include(a => a.Bed).ThenInclude(b => b.Room)
                .Include(a => a.Doctor)
                .OrderByDescending(a => a.AdmissionDate)
                .ToListAsync();
        }

        public async Task<PatientAdmission?> GetByIdAsync(int id)
        {
            return await _context.PatientAdmissions
                .Include(a => a.Patient)
                .Include(a => a.Bed).ThenInclude(b => b.Room)
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        // المرضى اللي لسه في المستشفى (DischargeDate == null)
        public async Task<IEnumerable<PatientAdmission>> GetActiveAdmissionsAsync()
        {
            return await _context.PatientAdmissions
                .Include(a => a.Patient)
                .Include(a => a.Bed).ThenInclude(b => b.Room)
                .Include(a => a.Doctor)
                .Where(a => a.DischargeDate == null)
                .ToListAsync();
        }

        public async Task<IEnumerable<PatientAdmission>> GetByPatientAsync(int patientId)
        {
            return await _context.PatientAdmissions
                .Include(a => a.Bed).ThenInclude(b => b.Room)
                .Include(a => a.Doctor)
                .Where(a => a.PatientId == patientId)
                .OrderByDescending(a => a.AdmissionDate)
                .ToListAsync();
        }

        // الـ Admission الحالي للمريض (لو موجود)
        public async Task<PatientAdmission?> GetActiveAdmissionByPatientAsync(int patientId)
        {
            return await _context.PatientAdmissions
                .Include(a => a.Bed)
                .FirstOrDefaultAsync(a => a.PatientId == patientId && a.DischargeDate == null);
        }

        public async Task<PatientAdmission> CreateAsync(PatientAdmission admission)
        {
            _context.PatientAdmissions.Add(admission);
            await _context.SaveChangesAsync();
            return admission;
        }

        // Discharge — بنحط تاريخ الخروج وبنغير الـ Bed لـ Available
        public async Task<bool> DischargeAsync(int id)
        {
            var admission = await _context.PatientAdmissions
                .Include(a => a.Bed)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (admission == null || admission.DischargeDate != null) return false;

            // تحديث الـ Admission
            admission.DischargeDate = DateTime.UtcNow;

            // تحرير السرير تلقائياً
            admission.Bed.Status = BedStatus.Available;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExistsAsync(int id)
            => await _context.PatientAdmissions.AnyAsync(a => a.Id == id);
    }
}

    

