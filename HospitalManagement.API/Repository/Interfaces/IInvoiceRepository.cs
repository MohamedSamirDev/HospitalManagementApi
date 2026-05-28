using HospitalManagement.API.Enums;
using HospitalManagement.API.Models;

namespace HospitalManagement.API.Repository.Interfaces
{
    public interface IInvoiceRepository
    {
        Task<IEnumerable<Invoice>> GetAllAsync();
        Task<Invoice?> GetByIdAsync(int id);
        Task<IEnumerable<Invoice>> GetByPatientAsync(int patientId);
        Task<IEnumerable<Invoice>> GetByStatusAsync(InvoiceStatus status);
        Task<Invoice> CreateAsync(Invoice invoice);
        Task<bool> UpdateStatusAsync(int id, InvoiceStatus status);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);

    }
}
