using System.ComponentModel.DataAnnotations;

namespace ClinicAppointmentPortal.Models;

/// <summary>
/// Form model used by the patient Create and Edit pages. Binding a separate
/// form model (instead of the EF entity) keeps the UI layer cleanly
/// separated from the data-access layer (Q5).
/// </summary>
public class PatientFormModel : IValidatableObject
{
    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [RegularExpression(@"^[0-9+\-\s()]{7,20}$",
        ErrorMessage = "Enter a valid phone number (7-20 characters, digits with optional + - ( ) spaces).")]
    [Display(Name = "Phone")]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
    [Display(Name = "Email (optional)")]
    public string? Email { get; set; }

    [Display(Name = "Date of birth")]
    public DateOnly? DateOfBirth { get; set; }

    // Custom validation: date of birth must not be in the future.
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DateOfBirth.HasValue && DateOfBirth.Value > DateOnly.FromDateTime(DateTime.Today))
        {
            yield return new ValidationResult(
                "Date of birth cannot be in the future.",
                new[] { nameof(DateOfBirth) });
        }

        yield break;
    }
}
