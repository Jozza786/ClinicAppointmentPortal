namespace ClinicAppointmentPortal.Models;

/// <summary>Projection row for the patient appointment details report (LINQ Select, Q4-d).</summary>
public class PatientAppointmentRow
{
    public string PatientName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Reason { get; set; } = string.Empty;
    public Data.Entities.AppointmentStatus Status { get; set; }
}
