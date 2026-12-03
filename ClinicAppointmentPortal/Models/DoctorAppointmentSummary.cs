namespace ClinicAppointmentPortal.Models;

/// <summary>Projection row for the doctor-wise appointments report (LINQ GroupBy).</summary>
public class DoctorAppointmentSummary
{
    public int DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public int Total { get; set; }
    public int Scheduled { get; set; }
    public int Completed { get; set; }
    public int Cancelled { get; set; }
    public decimal EstimatedRevenue { get; set; }
}
