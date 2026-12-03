using ClinicAppointmentPortal.Data.Entities;
using ClinicAppointmentPortal.Models;
using ClinicAppointmentPortal.Repositories.Interfaces;
using ClinicAppointmentPortal.Services.Interfaces;

namespace ClinicAppointmentPortal.Services;

/// <summary>Doctor business logic.</summary>
public class DoctorService : IDoctorService
{
    private readonly IDoctorRepository _doctors;

    public DoctorService(IDoctorRepository doctors)
    {
        _doctors = doctors;
    }

    public Task<List<Doctor>> GetAllAsync() => _doctors.GetAllAsync();

    public Task<List<DoctorListItem>> GetAllWithAppointmentCountsAsync() => _doctors.GetAllWithAppointmentCountsAsync();

    public Task<Doctor?> GetByIdAsync(int id) => _doctors.GetByIdAsync(id);

    public async Task<OperationResult> AddAsync(DoctorFormModel model)
    {
        try
        {
            var doctor = new Doctor
            {
                FullName = model.FullName.Trim(),
                Specialization = model.Specialization.Trim(),
                ConsultationFee = model.ConsultationFee
            };

            await _doctors.AddAsync(doctor);
            return OperationResult.Ok($"Doctor '{doctor.FullName}' ({doctor.Specialization}) was added successfully.");
        }
        catch (Exception ex)
        {
            return OperationResult.Fail("The doctor could not be saved. " + ex.Message);
        }
    }
}
