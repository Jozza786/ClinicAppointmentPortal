using ClinicAppointmentPortal.Data.Entities;

namespace ClinicAppointmentPortal.Repositories.Interfaces;

/// <summary>Data access for Patient entities (called by PatientService).</summary>
public interface IPatientRepository
{
    /// <summary>Read-only list, ordered by name. Uses AsNoTracking (Q4).</summary>
    Task<List<Patient>> GetAllAsync();

    /// <summary>Q2 LINQ search: patients whose name OR phone contains the term.</summary>
    Task<List<Patient>> SearchAsync(string? searchTerm);

    /// <summary>Returns a TRACKED entity (used for edits) or null if not found (Q3/Q4).</summary>
    Task<Patient?> GetByIdAsync(int id);

    /// <summary>Tracked count of appointments linked to the patient.</summary>
    Task<bool> HasAppointmentsAsync(int patientId);

    /// <summary>Duplicate-phone check for validation.</summary>
    Task<bool> PhoneExistsAsync(string phone, int? excludePatientId);

    Task AddAsync(Patient patient);
    Task UpdateAsync(Patient patient);
    Task<bool> DeleteAsync(int id);
    Task<int> CountAsync();
}
