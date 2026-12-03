using ClinicAppointmentPortal.Data.Entities;
using ClinicAppointmentPortal.Models;
using ClinicAppointmentPortal.Repositories.Interfaces;
using ClinicAppointmentPortal.Services.Interfaces;

namespace ClinicAppointmentPortal.Services;

/// <summary>Appointment business logic: updates, deletes, reports, loading demo.</summary>
public class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _appointments;

    public AppointmentService(IAppointmentRepository appointments)
    {
        _appointments = appointments;
    }

    public Task<List<Appointment>> GetFilteredAsync(int? doctorId, AppointmentStatus? status, DateTime? from, DateTime? to)
        => _appointments.GetFilteredAsync(doctorId, status, from, to);

    public Task<Appointment?> GetByIdWithDetailsAsync(int id) => _appointments.GetByIdWithDetailsAsync(id);

    public async Task<OperationResult> UpdateAsync(int id, AppointmentEditFormModel model)
    {
        // Tracked entity loaded from the same context, so SaveChanges persists it.
        var appointment = await _appointments.GetByIdWithDetailsAsync(id);
        if (appointment is null)
        {
            return OperationResult.Fail($"Appointment #{id} was not found. It may have been deleted by another user.");
        }

        try
        {
            appointment.AppointmentDate = model.AppointmentDate;
            appointment.Reason = model.Reason.Trim();
            appointment.Status = model.Status;

            await _appointments.UpdateAsync(appointment);

            var message = model.Status == AppointmentStatus.Cancelled
                ? $"Appointment #{id} was updated and marked as CANCELLED."
                : $"Appointment #{id} for {appointment.Patient.FullName} was updated successfully.";

            return OperationResult.Ok(message);
        }
        catch (Exception ex)
        {
            return OperationResult.Fail("The changes could not be saved. " + ex.Message);
        }
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var appointment = await _appointments.GetByIdAsNoTrackingAsync(id);
        if (appointment is null)
        {
            return OperationResult.Fail($"Appointment #{id} was not found. Nothing was deleted.");
        }

        try
        {
            // The linked payment row is removed automatically (cascade FK).
            await _appointments.DeleteAsync(id);
            return OperationResult.Ok($"Appointment #{id} was deleted together with its payment record.");
        }
        catch (Exception ex)
        {
            return OperationResult.Fail("The appointment could not be deleted. " + ex.Message);
        }
    }

    // ---------- Reports (Q4) ----------

    public Task<Dictionary<AppointmentStatus, int>> GetStatusCountsAsync() => _appointments.GetStatusCountsAsync();

    public Task<List<DoctorAppointmentSummary>> GetDoctorWiseSummaryAsync() => _appointments.GetDoctorWiseSummaryAsync();

    public Task<List<Appointment>> GetByDateRangeAsync(DateTime from, DateTime to) => _appointments.GetByDateRangeAsync(from, to);

    public Task<List<PatientAppointmentRow>> GetPatientAppointmentDetailsAsync() => _appointments.GetPatientAppointmentDetailsAsync();

    public Task<int> CountTodayAsync() => _appointments.CountTodayAsync();

    public Task<int> CountUpcomingAsync() => _appointments.CountUpcomingAsync();

    // ---------- Explicit-loading demonstration (Q4) ----------

    public Task<Patient?> GetPatientForLoadingDemoAsync(int id) => _appointments.GetPatientTrackedAsync(id);

    public async Task<List<Appointment>> ExplicitLoadAppointmentsAsync(Patient patient)
    {
        await _appointments.LoadAppointmentsExplicitlyAsync(patient);
        return patient.Appointments
            .OrderBy(a => a.AppointmentDate)
            .ToList();
    }
}
