using FinalProjectAPI.Models;

namespace FinalProjectAPI.RepositoryPro.IRepositoryPro
{
    public interface IPatientRepository : IRepository<Patient>
    {
        Task<Patient?> GetPatientWithAppointmentsAsync(int id);
        Task<Patient?> GetPatientWithMedicalRecordsAsync(int id);
        Task<bool> IsEmailUniqueAsync(string email, int? excludeId = null);
    }
}
