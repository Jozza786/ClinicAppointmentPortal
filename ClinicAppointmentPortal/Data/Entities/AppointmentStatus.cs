namespace ClinicAppointmentPortal.Data.Entities;

/// <summary>
/// Appointment status. Stored in the database as a readable string
/// (Scheduled / Completed / Cancelled) - see ClinicDbContext.OnModelCreating.
/// </summary>
public enum AppointmentStatus
{
    Scheduled = 1,
    Completed = 2,
    Cancelled = 3
}
