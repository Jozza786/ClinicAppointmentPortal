using ClinicAppointmentPortal.Data.Entities;
using ClinicAppointmentPortal.Models;

namespace ClinicAppointmentPortal.Repositories.Interfaces;

/// <summary>
/// Data access for Appointment entities plus the LINQ report queries (Q4).
/// All list/report queries use eager loading (Include) and AsNoTracking.
/// </summary>
public interface IAppointmentRepository
{
    /// <summary>
    /// Q4-(a)/(b): combined LINQ filter - appointments for a selected doctor,
    /// within a date range and/or by status, ordered by date. Eager loads
    /// Patient, Doctor and Payment.
    /// </summary>
    Task<List<Appointment>> GetFilteredAsync(int? doctorId, AppointmentStatus? status, DateTime? from, DateTime? to);

    /// <summary>Q4-(b): appointments within a date range ordered by date (ascending).</summary>
    Task<List<Appointment>> GetByDateRangeAsync(DateTime from, DateTime to);

    /// <summary>Q4-(c): count of appointments by status (GroupBy).</summary>
    Task<Dictionary<AppointmentStatus, int>> GetStatusCountsAsync();

    /// <summary>Doctor-wise appointment summary (GroupBy + conditional counts + Sum).</summary>
    Task<List<DoctorAppointmentSummary>> GetDoctorWiseSummaryAsync();

    /// <summary>Q4-(d): patient names with their appointment details (Select projection).</summary>
    Task<List<PatientAppointmentRow>> GetPatientAppointmentDetailsAsync();

    /// <summary>Tracked appointment with related data, or null if not found (Q3).</summary>
    Task<Appointment?> GetByIdWithDetailsAsync(int id);

    /// <summary>Tracked patient for the explicit-loading demonstration (Q4).</summary>
    Task<Patient?> GetPatientTrackedAsync(int id);

    /// <summary>
    /// Q4 explicit loading: uses DbContext.Entry(...).Collection(...).LoadAsync()
    /// instead of Include() to load the patient's appointments on demand.
    /// </summary>
    Task LoadAppointmentsExplicitlyAsync(Patient patient);

    Task<Appointment?> GetByIdAsNoTrackingAsync(int id);
    Task AddAsync(Appointment appointment);
    Task UpdateAsync(Appointment appointment);
    Task<bool> DeleteAsync(int id);
    Task<int> CountTodayAsync();
    Task<int> CountUpcomingAsync();
}
