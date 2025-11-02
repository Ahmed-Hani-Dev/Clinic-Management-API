using FinalProjectAPI.Models;

namespace FinalProjectAPI.RepositoryPro.IRepositoryPro
{
   
    
        public interface IAppointmentRepository : IRepository<Appointment>
        {
            Task<IEnumerable<Appointment>> GetAppointmentsByPatientAsync(int patientId);
            Task<IEnumerable<Appointment>> GetAppointmentsByDoctorAsync(int doctorId);
            Task<IEnumerable<Appointment>> GetAppointmentsByDateAsync(DateTime date);
            Task<IEnumerable<Appointment>> GetUpcomingAppointmentsAsync();
            Task<Appointment?> GetAppointmentWithDetailsAsync(int id);
        }
    
}
