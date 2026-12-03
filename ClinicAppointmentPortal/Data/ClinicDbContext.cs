using ClinicAppointmentPortal.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointmentPortal.Data;

/// <summary>
/// Q1: EF Core DbContext. One DbSet per entity; primary keys, foreign keys,
/// string lengths and delete behaviour are configured in OnModelCreating.
/// </summary>
public class ClinicDbContext : DbContext
{
    public ClinicDbContext(DbContextOptions<ClinicDbContext> options)
        : base(options)
    {
    }

    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ---------- Patient ----------
        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasKey(p => p.PatientId);
            entity.Property(p => p.FullName).HasMaxLength(100).IsRequired();
            entity.Property(p => p.Phone).HasMaxLength(20).IsRequired();
            entity.Property(p => p.Email).HasMaxLength(150);
            entity.Property(p => p.DateOfBirth).HasColumnType("date");

            // Helpful index for the LINQ search feature (search by phone).
            entity.HasIndex(p => p.Phone);

            entity.HasMany(p => p.Appointments)
                  .WithOne(a => a.Patient)
                  .HasForeignKey(a => a.PatientId)
                  .OnDelete(DeleteBehavior.Restrict); // staff must delete/cancel appointments first
        });

        // ---------- Doctor ----------
        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.HasKey(d => d.DoctorId);
            entity.Property(d => d.FullName).HasMaxLength(100).IsRequired();
            entity.Property(d => d.Specialization).HasMaxLength(80).IsRequired();
            entity.Property(d => d.ConsultationFee).HasColumnType("decimal(10,2)");

            entity.HasMany(d => d.Appointments)
                  .WithOne(a => a.Doctor)
                  .HasForeignKey(a => a.DoctorId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ---------- Appointment ----------
        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(a => a.AppointmentId);
            entity.Property(a => a.Reason).HasMaxLength(200).IsRequired();

            // Store the enum as a readable string (Scheduled / Completed / Cancelled).
            entity.Property(a => a.Status)
                  .HasConversion<string>()
                  .HasMaxLength(20);

            entity.HasIndex(a => a.AppointmentDate); // used by the date-range report
        });

        // ---------- Payment ----------
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(p => p.PaymentId);
            entity.Property(p => p.Amount).HasColumnType("decimal(10,2)");
            entity.Property(p => p.Method)
                  .HasConversion<string>()
                  .HasMaxLength(20);

            // 1-to-1: each appointment has at most one payment.
            // Cascade: deleting an appointment also removes its payment record.
            entity.HasOne(p => p.Appointment)
                  .WithOne(a => a.Payment)
                  .HasForeignKey<Payment>(p => p.AppointmentId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
