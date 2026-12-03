namespace ClinicAppointmentPortal.Models;

/// <summary>Projection row: doctor information plus its appointment count (LINQ Select).</summary>
public class DoctorListItem
{
    public int DoctorId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public decimal ConsultationFee { get; set; }
    public int AppointmentCount { get; set; }
}
