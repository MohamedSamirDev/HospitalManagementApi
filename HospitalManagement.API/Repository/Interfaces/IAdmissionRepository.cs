using HospitalManagement.API.Models;

namespace HospitalManagement.API.Repository.Interfaces
{
    public interface IAdmissionRepository
    {
        Task<IEnumerable<PatientAdmission>> GetAllAsync();
        Task<PatientAdmission?> GetByIdAsync(int id);
        Task<IEnumerable<PatientAdmission>> GetActiveAdmissionsAsync();
        Task<IEnumerable<PatientAdmission>> GetByPatientAsync(int patientId);
        Task<PatientAdmission?> GetActiveAdmissionByPatientAsync(int patientId);
        Task<PatientAdmission> CreateAsync(PatientAdmission admission);
        Task<bool> DischargeAsync(int id);
        Task<bool> ExistsAsync(int id);

    }
}
