using ClinicAppointmentPortal.Data.Entities;

namespace ClinicAppointmentPortal.Repositories.Interfaces;

/// <summary>Data access for Payment entities. Used by BookingService inside the transaction (Q5).</summary>
public interface IPaymentRepository
{
    Task AddAsync(Payment payment);
    Task<Payment?> GetByAppointmentAsync(int appointmentId);
}
