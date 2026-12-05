using MedLink.Domain.Entities;

namespace MedLink.Application.Interfaces.Repositories;

public interface IUnitOfWork : IDisposable
{
    IGenericRepository<Hospital> Hospitals { get; }
    IGenericRepository<Patient> Patients { get; }
    IGenericRepository<MedicalRecord> MedicalRecords { get; }
    IGenericRepository<AccessLog> AccessLogs { get; }

    Task<int> SaveChangesAsync();
}