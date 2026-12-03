namespace ClinicAppointmentPortal.Models;

/// <summary>Result of the transactional booking workflow (Q5).</summary>
public record BookingResult(bool Success, string Message, int AppointmentId, int PaymentId, decimal Amount)
{
    public static BookingResult Ok(int appointmentId, int paymentId, decimal amount, string message)
        => new(true, message, appointmentId, paymentId, amount);

    public static BookingResult Fail(string message)
        => new(false, message, 0, 0, 0);
}
