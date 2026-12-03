using ClinicAppointmentPortal.Data.Entities;
using ClinicAppointmentPortal.Models;

namespace ClinicAppointmentPortal.Services.Interfaces;

/// <summary>Business operations for patients (called by Razor pages).</summary>
public interface IPatientService
{
    Task<List<Patient>> GetAllAsync();
    Task<List<Patient>> SearchAsync(string? searchTerm);
    Task<Patient?> GetByIdAsync(int id);
    Task<int> CountAsync();

    Task<OperationResult> AddAsync(PatientFormModel model);
    Task<OperationResult> UpdateAsync(int id, PatientFormModel model);
    Task<OperationResult> DeleteAsync(int id);
}
