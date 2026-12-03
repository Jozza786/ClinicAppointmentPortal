namespace ClinicAppointmentPortal.Data.Entities;

/// <summary>
/// Q1 entity. One patient can have many appointments (1-to-many).
/// </summary>
public class Patient
{
    public int PatientId { get; set; }                       // Primary key

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.StringLength(150)]
    [System.ComponentModel.DataAnnotations.EmailAddress]
    public string? Email { get; set; }

    public DateOnly? DateOfBirth { get; set; }               // Maps to SQL Server 'date'

    // Navigation property: appointments booked by this patient.
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
