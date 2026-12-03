using System.ComponentModel.DataAnnotations;

namespace ClinicAppointmentPortal.Models;

/// <summary>Form model for the "Add doctor" panel on the Doctors page.</summary>
public class DoctorFormModel
{
    [Required(ErrorMessage = "Doctor name is required.")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Specialization is required.")]
    [StringLength(80, ErrorMessage = "Specialization cannot exceed 80 characters.")]
    [Display(Name = "Specialization")]
    public string Specialization { get; set; } = string.Empty;

    [Range(0, 1_000_000, ErrorMessage = "Consultation fee must be between 0 and 1,000,000.")]
    [Display(Name = "Consultation fee (Rs.)")]
    public decimal ConsultationFee { get; set; }
}
