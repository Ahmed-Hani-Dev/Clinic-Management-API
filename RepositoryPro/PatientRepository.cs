using FinalProjectAPI.Models;
using FinalProjectAPI.RepositoryPro.IRepositoryPro;
using Microsoft.EntityFrameworkCore;

namespace FinalProjectAPI.RepositoryPro
{
    public class PatientRepository : Repository<Patient>, IPatientRepository
    {
        public PatientRepository(ClinicDbContext context) : base(context) { }

        public async Task<Patient?> GetPatientWithAppointmentsAsync(int id)
        {
            return await _dbSet
                .Include(p => p.Appointments)
                    .ThenInclude(a => a.Doctor)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Patient?> GetPatientWithMedicalRecordsAsync(int id)
        {
            return await _dbSet
                .Include(p => p.MedicalRecords)
                    .ThenInclude(m => m.Doctor)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<bool> IsEmailUniqueAsync(string email, int? excludeId = null)
        {
            if (excludeId.HasValue)
            {
                return !await _dbSet.AnyAsync(p => p.Email == email && p.Id != excludeId.Value);
            }
            return !await _dbSet.AnyAsync(p => p.Email == email);
        }
    }
}
