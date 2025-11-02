using FinalProjectAPI.Models;
using FinalProjectAPI.RepositoryPro.IRepositoryPro;
using Microsoft.EntityFrameworkCore;

namespace FinalProjectAPI.RepositoryPro
{
    public class DoctorRepository : Repository<Doctor>, IDoctorRepository
    {
        public DoctorRepository(ClinicDbContext context) : base(context) { }

        public async Task<IEnumerable<Doctor>> GetDoctorsBySpecializationAsync(string specialization)
        {
            return await _dbSet
                .Where(d => d.Specialization.ToLower().Contains(specialization.ToLower()))
                .ToListAsync();
        }

        public async Task<Doctor?> GetDoctorWithAppointmentsAsync(int id)
        {
            return await _dbSet
                .Include(d => d.Appointments)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<bool> IsEmailUniqueAsync(string email, int? excludeId = null)
        {
            if (excludeId.HasValue)
            {
                return !await _dbSet.AnyAsync(d => d.Email == email && d.Id != excludeId.Value);
            }
            return !await _dbSet.AnyAsync(d => d.Email == email);
        }

        public async Task<bool> IsLicenseNumberUniqueAsync(string licenseNumber, int? excludeId = null)
        {
            if (excludeId.HasValue)
            {
                return !await _dbSet.AnyAsync(d => d.LicenseNumber == licenseNumber && d.Id != excludeId.Value);
            }
            return !await _dbSet.AnyAsync(d => d.LicenseNumber == licenseNumber);
        }
    }
}
