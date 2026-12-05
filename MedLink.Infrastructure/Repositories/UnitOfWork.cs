using MedLink.Application.Interfaces.Repositories;
using MedLink.Domain.Entities;
using MedLink.Infrastructure.Data;

namespace MedLink.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Hospitals = new GenericRepository<Hospital>(context);
        Patients = new GenericRepository<Patient>(context);
        MedicalRecords = new GenericRepository<MedicalRecord>(context);
        AccessLogs = new GenericRepository<AccessLog>(context);
    }

    public IGenericRepository<Hospital> Hospitals { get; }
    public IGenericRepository<Patient> Patients { get; }
    public IGenericRepository<MedicalRecord> MedicalRecords { get; }
    public IGenericRepository<AccessLog> AccessLogs { get; }

    public async Task<int> SaveChangesAsync()
        => await _context.SaveChangesAsync();

    public void Dispose()
        => _context.Dispose();
}