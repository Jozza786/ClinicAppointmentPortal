using ClinicAppointmentPortal.Data.Entities;
using ClinicAppointmentPortal.Models;

namespace ClinicAppointmentPortal.Repositories.Interfaces;

/// <summary>Data access for Doctor entities (called by DoctorService).</summary>
public interface IDoctorRepository
{
    /// <summary>Read-only list ordered by name. Uses AsNoTracking (Q4).</summary>
    Task<List<Doctor>> GetAllAsync();

    /// <summary>Projection query: doctors with their (non-cancelled) appointment count.</summary>
    Task<List<DoctorListItem>> GetAllWithAppointmentCountsAsync();

    /// <summary>Returns a TRACKED entity or null if not found.</summary>
    Task<Doctor?> GetByIdAsync(int id);

    Task AddAsync(Doctor doctor);
}
