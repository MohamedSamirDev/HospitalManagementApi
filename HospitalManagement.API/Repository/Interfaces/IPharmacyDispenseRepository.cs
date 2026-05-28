using HospitalManagement.API.Models;

namespace HospitalManagement.API.Repository.Interfaces
{
    public interface IPharmacyDispenseRepository
    {
        Task<IEnumerable<PharmacyDispense>> GetAllAsync();
        Task<PharmacyDispense?> GetByIdAsync(int id);
        Task<PharmacyDispense?> GetByPrescriptionAsync(int prescriptionId);
        Task<PharmacyDispense> CreateAsync(PharmacyDispense dispense);
        Task<bool> UpdateAsync(PharmacyDispense dispense);
        Task<bool> ExistsAsync(int id);
        Task<bool> PrescriptionAlreadyDispensedAsync(int prescriptionId);

    }
}
