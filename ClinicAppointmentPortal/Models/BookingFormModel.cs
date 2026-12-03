using System.ComponentModel.DataAnnotations;
using ClinicAppointmentPortal.Data.Entities;

namespace ClinicAppointmentPortal.Models;

/// <summary>
/// Form model for booking a new appointment. The booking page posts this to
/// IBookingService.BookAppointmentWithPaymentAsync, which saves the
/// appointment AND its payment inside one EF Core transaction (Q5).
/// </summary>
public class BookingFormModel : IValidatableObject
{
    [Range(1, int.MaxValue, ErrorMessage = "Please select a patient.")]
    [Display(Name = "Patient")]
    public int PatientId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a doctor.")]
    [Display(Name = "Doctor")]
    public int DoctorId { get; set; }

    [Display(Name = "Appointment date and time")]
    public DateTime AppointmentDate { get; set; } = DateTime.Today.AddDays(1).AddHours(10);

    [Required(ErrorMessage = "Reason is required.")]
    [StringLength(200, ErrorMessage = "Reason cannot exceed 200 characters.")]
    [Display(Name = "Reason for visit")]
    public string Reason { get; set; } = string.Empty;

    [Display(Name = "Payment method")]
    public PaymentMethod Method { get; set; } = PaymentMethod.Cash;

    [Display(Name = "Simulate payment failure (demonstrates rollback)")]
    public bool SimulatePaymentFailure { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (AppointmentDate < DateTime.Now.AddMinutes(-5))
        {
            yield return new ValidationResult(
                "The appointment date must be today or a future date.",
                new[] { nameof(AppointmentDate) });
        }

        yield break;
    }
}
