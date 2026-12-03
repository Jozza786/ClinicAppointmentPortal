using ClinicAppointmentPortal.Data;
using ClinicAppointmentPortal.Data.Entities;
using ClinicAppointmentPortal.Models;
using ClinicAppointmentPortal.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointmentPortal.Repositories;

/// <summary>
/// All Appointment database access plus the Q4 LINQ report queries live here.
/// </summary>
public class AppointmentRepository : IAppointmentRepository
{
    private readonly ClinicDbContext _context;

    public AppointmentRepository(ClinicDbContext context)
    {
        _context = context;
    }

    // Q4: EAGER LOADING - Include() loads the related Patient, Doctor and
    // Payment rows in a single SQL query so the list can display names.
    // AsNoTracking because this list is read-only.
    public async Task<List<Appointment>> GetFilteredAsync(
        int? doctorId, AppointmentStatus? status, DateTime? from, DateTime? to)
    {
        var query = _context.Appointments
            .AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Include(a => a.Payment)
            .AsQueryable();

        if (doctorId.HasValue)
        {
            query = query.Where(a => a.DoctorId == doctorId.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(a => a.Status == status.Value);
        }

        if (from.HasValue)
        {
            query = query.Where(a => a.AppointmentDate >= from.Value);
        }

        if (to.HasValue)
        {
            // "< to + 1 day" makes the selected end date inclusive.
            query = query.Where(a => a.AppointmentDate < to.Value.AddDays(1));
        }

        return await query
            .OrderByDescending(a => a.AppointmentDate)
            .ThenBy(a => a.AppointmentId)
            .ToListAsync();
    }

    // Q4-(b): appointments within a date range, ordered by date (ascending).
    public async Task<List<Appointment>> GetByDateRangeAsync(DateTime from, DateTime to)
    {
        return await _context.Appointments
            .AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Where(a => a.AppointmentDate >= from && a.AppointmentDate < to.AddDays(1))
            .OrderBy(a => a.AppointmentDate)
            .ToListAsync();
    }

    // Q4-(c): count of appointments grouped by status (GroupBy -> SQL GROUP BY).
    public async Task<Dictionary<AppointmentStatus, int>> GetStatusCountsAsync()
    {
        var rows = await _context.Appointments
            .AsNoTracking()
            .GroupBy(a => a.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        return rows.ToDictionary(r => r.Status, r => r.Count);
    }

    // Doctor-wise report: the appointment counts per doctor are computed in
    // SQL with GROUP BY; the fee-based revenue is then calculated from the
    // fetched doctor rows (fee x active appointments).
    public async Task<List<DoctorAppointmentSummary>> GetDoctorWiseSummaryAsync()
    {
        var grouped = await _context.Appointments
            .AsNoTracking()
            .GroupBy(a => a.DoctorId)
            .Select(g => new
            {
                DoctorId = g.Key,
                Total = g.Count(),
                Scheduled = g.Count(a => a.Status == AppointmentStatus.Scheduled),
                Completed = g.Count(a => a.Status == AppointmentStatus.Completed),
                Cancelled = g.Count(a => a.Status == AppointmentStatus.Cancelled)
            })
            .ToListAsync();

        var doctors = await _context.Doctors
            .AsNoTracking()
            .ToListAsync();

        return grouped
            .Join(doctors,
                  g => g.DoctorId,
                  d => d.DoctorId,
                  (g, d) => new DoctorAppointmentSummary
                  {
                      DoctorId = d.DoctorId,
                      DoctorName = d.FullName,
                      Specialization = d.Specialization,
                      Total = g.Total,
                      Scheduled = g.Scheduled,
                      Completed = g.Completed,
                      Cancelled = g.Cancelled,
                      EstimatedRevenue = d.ConsultationFee * (g.Total - g.Cancelled)
                  })
            .OrderByDescending(s => s.Total)
            .ToList();
    }

    // Q4-(d): patient names WITH their appointment details using a Select
    // projection (no full entities are materialized, only the needed columns).
    public async Task<List<PatientAppointmentRow>> GetPatientAppointmentDetailsAsync()
    {
        return await _context.Appointments
            .AsNoTracking()
            .OrderBy(a => a.Patient.FullName)
            .ThenBy(a => a.AppointmentDate)
            .Select(a => new PatientAppointmentRow
            {
                PatientName = a.Patient.FullName,
                Phone = a.Patient.Phone,
                DoctorName = a.Doctor.FullName,
                Date = a.AppointmentDate,
                Reason = a.Reason,
                Status = a.Status
            })
            .ToListAsync();
    }

    // Tracked query with related data - used by the Edit page (Q3/Q4:
    // a TRACKED entity is required for updates).
    public async Task<Appointment?> GetByIdWithDetailsAsync(int id)
    {
        return await _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .FirstOrDefaultAsync(a => a.AppointmentId == id);
    }

    public async Task<Appointment?> GetByIdAsNoTrackingAsync(int id)
    {
        return await _context.Appointments
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.AppointmentId == id);
    }

    public async Task<Patient?> GetPatientTrackedAsync(int id)
    {
        return await _context.Patients.FirstOrDefaultAsync(p => p.PatientId == id);
    }

    // Q4 EXPLICIT LOADING: no Include() here. The related collection is
    // loaded on demand through the change-tracker Entry API. A filtered
    // include is attached so each appointment also carries its doctor.
    public async Task LoadAppointmentsExplicitlyAsync(Patient patient)
    {
        await _context.Entry(patient)
            .Collection(p => p.Appointments)
            .Query()
            .Include(a => a.Doctor)
            .LoadAsync();
    }

    public async Task AddAsync(Appointment appointment)
    {
        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Appointment appointment)
    {
        _context.Appointments.Update(appointment);
        await _context.SaveChangesAsync();
    }

    // Deletes an appointment; the linked payment row is removed automatically
    // because the FK uses Cascade delete (configured in OnModelCreating).
    public async Task<bool> DeleteAsync(int id)
    {
        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment is null)
        {
            return false;
        }

        _context.Appointments.Remove(appointment);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<int> CountTodayAsync()
    {
        var today = DateTime.Today;
        return await _context.Appointments
            .CountAsync(a => a.AppointmentDate >= today && a.AppointmentDate < today.AddDays(1));
    }

    public async Task<int> CountUpcomingAsync()
    {
        var now = DateTime.Now;
        return await _context.Appointments
            .CountAsync(a => a.AppointmentDate >= now && a.Status == AppointmentStatus.Scheduled);
    }
}
