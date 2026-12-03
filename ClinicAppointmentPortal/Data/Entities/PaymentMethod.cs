namespace ClinicAppointmentPortal.Data.Entities;

/// <summary>
/// Payment method used when a booking is confirmed.
/// Stored in the database as a readable string (Cash / Card / Online).
/// </summary>
public enum PaymentMethod
{
    Cash = 1,
    Card = 2,
    Online = 3
}
