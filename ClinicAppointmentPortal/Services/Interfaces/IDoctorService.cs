using ClinicAppointmentPortal.Data.Entities;
using ClinicAppointmentPortal.Models;

namespace ClinicAppointmentPortal.Services.Interfaces;

/// <summary>Business operations for doctors (called by Razor pages).</summary>
public interface IDoctorService
{
    Task<List<Doctor>> GetAllAsync();
    Task<List<DoctorListItem>> GetAllWithAppointmentCountsAsync();
    Task<Doctor?> GetByIdAsync(int id);
    Task<OperationResult> AddAsync(DoctorFormModel model);
}
