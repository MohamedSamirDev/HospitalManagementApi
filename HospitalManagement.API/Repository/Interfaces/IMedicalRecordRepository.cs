using HospitalManagement.API.Models;

namespace HospitalManagement.API.Repository.Interfaces
{
    public interface IMedicalRecordRepository
    {
        Task<IEnumerable<MedicalRecord>> GetAllAsync();
        Task<MedicalRecord?> GetByIdAsync(int id);
        Task<IEnumerable<MedicalRecord>> GetByPatientAsync(int patientId);
        Task<IEnumerable<MedicalRecord>> GetByDoctorAsync(int doctorId);
        Task<MedicalRecord> CreateAsync(MedicalRecord record);
        Task<bool> UpdateAsync(MedicalRecord record);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);

    }
}
