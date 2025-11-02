using FinalProjectAPI.Models;
using FinalProjectAPI.RepositoryPro.IRepositoryPro;
using Microsoft.EntityFrameworkCore;

namespace FinalProjectAPI.RepositoryPro
{
    public class MedicalRecordRepository : Repository<MedicalRecord>, IMedicalRecordRepository
    {
        public MedicalRecordRepository(ClinicDbContext context) : base(context) { }

        public async Task<IEnumerable<MedicalRecord>> GetRecordsByPatientAsync(int patientId)
        {
            return await _dbSet
                .Include(m => m.Doctor)
                .Include(m => m.Patient)
                .Where(m => m.PatientId == patientId)
                .OrderByDescending(m => m.VisitDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<MedicalRecord>> GetRecordsByDoctorAsync(int doctorId)
        {
            return await _dbSet
                .Include(m => m.Doctor)
                .Include(m => m.Patient)
                .Where(m => m.DoctorId == doctorId)
                .OrderByDescending(m => m.VisitDate)
                .ToListAsync();
        }

        public async Task<MedicalRecord?> GetRecordWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(m => m.Doctor)
                .Include(m => m.Patient)
                .FirstOrDefaultAsync(m => m.Id == id);
        }
    }
}
