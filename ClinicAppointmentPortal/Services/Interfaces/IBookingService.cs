using ClinicAppointmentPortal.Models;

namespace ClinicAppointmentPortal.Services.Interfaces;

/// <summary>
/// Multi-step booking workflow executed inside ONE EF Core transaction (Q5):
/// the Appointment and its Payment are committed together or rolled back together.
/// </summary>
public interface IBookingService
{
    Task<BookingResult> BookAppointmentWithPaymentAsync(BookingFormModel request);
}
