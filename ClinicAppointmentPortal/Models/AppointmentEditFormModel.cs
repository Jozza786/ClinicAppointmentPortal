using System.ComponentModel.DataAnnotations;
using ClinicAppointmentPortal.Data.Entities;

namespace ClinicAppointmentPortal.Models;

/// <summary>Form model used by the appointment Edit page (update date / reason / status).</summary>
public class AppointmentEditFormModel : IValidatableObject
{
    [Display(Name = "Appointment date and time")]
    public DateTime AppointmentDate { get; set; }

    [Required(ErrorMessage = "Reason is required.")]
    [StringLength(200, ErrorMessage = "Reason cannot exceed 200 characters.")]
    [Display(Name = "Reason for visit")]
    public string Reason { get; set; } = string.Empty;

    [Display(Name = "Status")]
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (AppointmentDate == default)
        {
            yield return new ValidationResult(
                "The appointment date is required.",
                new[] { nameof(AppointmentDate) });
        }

        yield break;
    }
}
