using FinalProjectAPI.Models;

namespace FinalProjectAPI.RepositoryPro.IRepositoryPro
{
    public interface IDoctorRepository : IRepository<Doctor>
    {
        Task<IEnumerable<Doctor>> GetDoctorsBySpecializationAsync(string specialization);
        Task<Doctor?> GetDoctorWithAppointmentsAsync(int id);
        Task<bool> IsEmailUniqueAsync(string email, int? excludeId = null);
        Task<bool> IsLicenseNumberUniqueAsync(string licenseNumber, int? excludeId = null);
    }
}
