
using MedLink.Domain.Entities;
using MedLink.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Hospital> Hospitals => Set<Hospital>();
    public DbSet<MedicalRecord> MedicalRecords => Set<MedicalRecord>();
    public DbSet<AccessLog> AccessLogs => Set<AccessLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // ===== Patient =====
        builder.Entity<Patient>(e =>
        {
            e.HasIndex(p => p.NationalId).IsUnique();
            e.Property(p => p.NationalId).IsRequired().HasMaxLength(14);
            e.Property(p => p.FullName).IsRequired().HasMaxLength(200);
            e.Property(p => p.EmergencyContactName).HasMaxLength(200);
            e.Property(p => p.EmergencyContactPhone).HasMaxLength(20);
        });

        // ===== Hospital =====
        builder.Entity<Hospital>(e =>
        {
            e.Property(h => h.Name).IsRequired().HasMaxLength(200);
            e.Property(h => h.City).IsRequired().HasMaxLength(100);
            e.Property(h => h.Phone).HasMaxLength(20);
        });

        // ===== MedicalRecord =====
        builder.Entity<MedicalRecord>(e =>
        {
            e.Property(m => m.Title).IsRequired().HasMaxLength(200);
            e.Property(m => m.Notes).HasMaxLength(2000);
            e.Property(m => m.FilePath).HasMaxLength(500);
            e.Property(m => m.AddedByUserId).IsRequired().HasMaxLength(450);

            e.HasOne(m => m.Patient)
             .WithMany(p => p.MedicalRecords)
             .HasForeignKey(m => m.PatientId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(m => m.Hospital)
             .WithMany(h => h.MedicalRecords)
             .HasForeignKey(m => m.HospitalId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ===== AccessLog =====
        builder.Entity<AccessLog>(e =>
        {
            e.Property(a => a.AccessedByUserId).IsRequired().HasMaxLength(450);
            e.Property(a => a.Reason).HasMaxLength(500);

            e.HasOne(a => a.Patient)
             .WithMany()
             .HasForeignKey(a => a.PatientId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(a => a.Hospital)
             .WithMany()
             .HasForeignKey(a => a.HospitalId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(a => new { a.PatientId, a.CreatedAt });
        });

        // ===== ApplicationUser =====
        builder.Entity<ApplicationUser>(e =>
        {
            e.Property(u => u.FullName).IsRequired().HasMaxLength(200);
            e.Property(u => u.NationalId).IsRequired().HasMaxLength(14);
            e.HasIndex(u => u.NationalId).IsUnique();
        });
        // ===== Global Query Filter (Soft Delete) =====
        builder.Entity<Patient>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<Hospital>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<MedicalRecord>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<AccessLog>().HasQueryFilter(e => !e.IsDeleted);
    }
}