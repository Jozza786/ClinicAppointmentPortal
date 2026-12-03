namespace ClinicAppointmentPortal.Data.Entities;

/// <summary>
/// Booking/payment record created together with an Appointment in the same
/// EF Core transaction (Q5). If any step fails, BOTH rows are rolled back.
/// </summary>
public class Payment
{
    public int PaymentId { get; set; }                       // Primary key

    public int AppointmentId { get; set; }                   // Foreign key -> Appointment (1-to-1)

    [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "decimal(10,2)")]
    public decimal Amount { get; set; }

    public DateTime PaidOn { get; set; }

    [System.ComponentModel.DataAnnotations.StringLength(20)]
    public PaymentMethod Method { get; set; } = PaymentMethod.Cash;

    public Appointment Appointment { get; set; } = null!;
}
