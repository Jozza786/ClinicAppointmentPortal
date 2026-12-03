using ClinicAppointmentPortal.Data.Entities;
using ClinicAppointmentPortal.Models;

namespace ClinicAppointmentPortal.Services.Interfaces;

/// <summary>
/// Business operations for appointments and reports (called by Razor pages).
/// </summary>
public interface IAppointmentService
{
    Task<List<Appointment>> GetFilteredAsync(int? doctorId, AppointmentStatus? status, DateTime? from, DateTime? to);
    Task<Appointment?> GetByIdWithDetailsAsync(int id);

    Task<OperationResult> UpdateAsync(int id, AppointmentEditFormModel model);
    Task<OperationResult> DeleteAsync(int id);

    // Reports (Q4)
    Task<Dictionary<AppointmentStatus, int>> GetStatusCountsAsync();
    Task<List<DoctorAppointmentSummary>> GetDoctorWiseSummaryAsync();
    Task<List<Appointment>> GetByDateRangeAsync(DateTime from, DateTime to);
    Task<List<PatientAppointmentRow>> GetPatientAppointmentDetailsAsync();
    Task<int> CountTodayAsync();
    Task<int> CountUpcomingAsync();

    // Explicit-loading demonstration (Q4)
    Task<Patient?> GetPatientForLoadingDemoAsync(int id);
    Task<List<Appointment>> ExplicitLoadAppointmentsAsync(Patient patient);
}
