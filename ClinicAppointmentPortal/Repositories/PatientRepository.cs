using ClinicAppointmentPortal.Data;
using ClinicAppointmentPortal.Data.Entities;
using ClinicAppointmentPortal.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointmentPortal.Repositories;

/// <summary>
/// All Patient database access lives here - Razor components never touch the
/// DbContext directly (Q5: clean UI / data-access separation).
/// </summary>
public class PatientRepository : IPatientRepository
{
    private readonly ClinicDbContext _context;

    public PatientRepository(ClinicDbContext context)
    {
        _context = context;
    }

    // Q4: read-only query -> AsNoTracking is appropriate because the rows are
    // only displayed, never updated.
    public async Task<List<Patient>> GetAllAsync()
    {
        return await _context.Patients
            .AsNoTracking()
            .OrderBy(p => p.FullName)                 // LINQ sorting
            .ToListAsync();
    }

    // Q2 LINQ search/filter: name OR phone contains the search term.
    // ToLower() keeps the search case-insensitive regardless of the SQL
    // Server collation used on the lab machine.
    public async Task<List<Patient>> SearchAsync(string? searchTerm)
    {
        var query = _context.Patients.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim().ToLower();
            query = query.Where(p =>
                p.FullName.ToLower().Contains(term) ||
                p.Phone.ToLower().Contains(term));
        }

        return await query.OrderBy(p => p.FullName).ToListAsync();
    }

    // Q4: tracked entity (no AsNoTracking) - the edit page changes it and
    // calls SaveChanges, so tracking is REQUIRED here.
    public async Task<Patient?> GetByIdAsync(int id)
    {
        return await _context.Patients.FirstOrDefaultAsync(p => p.PatientId == id);
    }

    public async Task<bool> HasAppointmentsAsync(int patientId)
    {
        return await _context.Appointments.AnyAsync(a => a.PatientId == patientId);
    }

    public async Task<bool> PhoneExistsAsync(string phone, int? excludePatientId)
    {
        return await _context.Patients
            .AnyAsync(p => p.Phone == phone && (excludePatientId == null || p.PatientId != excludePatientId));
    }

    public async Task AddAsync(Patient patient)
    {
        _context.Patients.Add(patient);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Patient patient)
    {
        _context.Patients.Update(patient);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var patient = await _context.Patients.FindAsync(id);
        if (patient is null)
        {
            return false;
        }

        _context.Patients.Remove(patient);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<int> CountAsync()
    {
        return await _context.Patients.CountAsync();
    }
}
