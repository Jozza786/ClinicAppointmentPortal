namespace ClinicAppointmentPortal.Data.Entities;

/// <summary>
/// Q1 entity. Appointment is the linking (associative) entity between Patient and Doctor:
/// many appointments per patient, many appointments per doctor.
/// </summary>
public class Appointment
{
    public int AppointmentId { get; set; }                   // Primary key

    public int PatientId { get; set; }                       // Foreign key -> Patient
    public int DoctorId { get; set; }                        // Foreign key -> Doctor

    public DateTime AppointmentDate { get; set; }

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(200)]
    public string Reason { get; set; } = string.Empty;

    public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;

    // Navigation properties (loaded with Include() = eager loading, or explicitly).
    public Patient Patient { get; set; } = null!;
    public Doctor Doctor { get; set; } = null!;

    // One optional payment row created together with the appointment inside ONE transaction (Q5).
    public Payment? Payment { get; set; }
}
