namespace ClinicAppointmentPortal.Data.Entities;

/// <summary>
/// Q1 entity. One doctor can have many appointments (1-to-many).
/// </summary>
public class Doctor
{
    public int DoctorId { get; set; }                        // Primary key

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(80)]
    public string Specialization { get; set; } = string.Empty;

    // decimal(10,2) column; used as the payment amount when a booking is made.
    [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "decimal(10,2)")]
    public decimal ConsultationFee { get; set; }

    // Navigation property: appointments assigned to this doctor.
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
