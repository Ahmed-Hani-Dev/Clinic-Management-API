using FinalProjectAPI.Models;

namespace FinalProjectAPI.RepositoryPro.IRepositoryPro
{
    public interface IMedicalRecordRepository : IRepository<MedicalRecord>
    {
        Task<IEnumerable<MedicalRecord>> GetRecordsByPatientAsync(int patientId);
        Task<IEnumerable<MedicalRecord>> GetRecordsByDoctorAsync(int doctorId);
        Task<MedicalRecord?> GetRecordWithDetailsAsync(int id);
    }
}
