using FinalProjectAPI.RepositoryPro.IRepositoryPro;

namespace FinalProjectAPI.UnitOfWorkPro
{
    public interface IUnitOfWork : IDisposable
    {
        IDoctorRepository Doctors { get; }
        IPatientRepository Patients { get; }
        IAppointmentRepository Appointments { get; }
        IMedicalRecordRepository MedicalRecords { get; }

        Task<int> SaveAsync();
        int Save();
    }
}
