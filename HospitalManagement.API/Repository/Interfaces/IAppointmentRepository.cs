using HospitalManagement.API.Enums;
using HospitalManagement.API.Models;

namespace HospitalManagement.API.Repository.Interfaces
{
    public interface IAppointmentRepository
    {
        Task<IEnumerable<Appointment>> GetAllAsync();
        Task<Appointment?> GetByIdAsync(int id);

        // مواعيد مريض معين
        Task<IEnumerable<Appointment>> GetByPatientAsync(int patientId);

        // مواعيد دكتور معين
        Task<IEnumerable<Appointment>> GetByDoctorAsync(int doctorId);

        // مواعيد يوم معين
        Task<IEnumerable<Appointment>> GetByDateAsync(DateTime date);

        Task<Appointment> CreateAsync(Appointment appointment);
        Task<bool> UpdateStatusAsync(int id, AppointmentStatus status);
        Task<bool> DeleteAsync(int id);

        // نتحقق إن الدكتور مالوش موعد تاني في نفس الوقت
        Task<bool> HasConflictAsync(int doctorId, DateTime date, TimeSpan time, int? excludeId = null);

    }
}
