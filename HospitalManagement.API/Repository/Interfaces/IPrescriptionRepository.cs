using HospitalManagement.API.Models;

namespace HospitalManagement.API.Repository.Interfaces
{
    public interface IPrescriptionRepository
    {
        Task<IEnumerable<Prescription>> GetAllAsync();
        Task<Prescription?> GetByIdAsync(int id);
        Task<IEnumerable<Prescription>> GetByPatientAsync(int patientId);
        Task<IEnumerable<Prescription>> GetByMedicalRecordAsync(int medicalRecordId);
        Task<Prescription> CreateAsync(Prescription prescription);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);

    }
}
