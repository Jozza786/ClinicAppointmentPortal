using ClinicAppointmentPortal.Data.Entities;
using ClinicAppointmentPortal.Models;
using ClinicAppointmentPortal.Repositories.Interfaces;
using ClinicAppointmentPortal.Services.Interfaces;

namespace ClinicAppointmentPortal.Services;

/// <summary>
/// Patient business logic: validation, mapping from form models to entities
/// and friendly success/error messages. Database work is delegated to
/// IPatientRepository.
/// </summary>
public class PatientService : IPatientService
{
    private readonly IPatientRepository _patients;

    public PatientService(IPatientRepository patients)
    {
        _patients = patients;
    }

    public Task<List<Patient>> GetAllAsync() => _patients.GetAllAsync();

    public Task<List<Patient>> SearchAsync(string? searchTerm) => _patients.SearchAsync(searchTerm);

    public Task<Patient?> GetByIdAsync(int id) => _patients.GetByIdAsync(id);

    public Task<int> CountAsync() => _patients.CountAsync();

    public async Task<OperationResult> AddAsync(PatientFormModel model)
    {
        try
        {
            if (await _patients.PhoneExistsAsync(model.Phone.Trim(), null))
            {
                return OperationResult.Fail($"A patient with phone number '{model.Phone.Trim()}' already exists. Please use a different number.");
            }

            var patient = new Patient
            {
                FullName = model.FullName.Trim(),
                Phone = model.Phone.Trim(),
                Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim(),
                DateOfBirth = model.DateOfBirth
            };

            await _patients.AddAsync(patient);
            return OperationResult.Ok($"Patient '{patient.FullName}' was registered successfully (Id {patient.PatientId}).");
        }
        catch (Exception ex)
        {
            return OperationResult.Fail("The patient could not be saved. " + ex.Message);
        }
    }

    public async Task<OperationResult> UpdateAsync(int id, PatientFormModel model)
    {
        // Tracked entity - EF Core persists changes made to it.
        var patient = await _patients.GetByIdAsync(id);
        if (patient is null)
        {
            return OperationResult.Fail($"Patient #{id} was not found. It may have been deleted by another user.");
        }

        try
        {
            if (await _patients.PhoneExistsAsync(model.Phone.Trim(), id))
            {
                return OperationResult.Fail($"Another patient already uses phone number '{model.Phone.Trim()}'.");
            }

            patient.FullName = model.FullName.Trim();
            patient.Phone = model.Phone.Trim();
            patient.Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim();
            patient.DateOfBirth = model.DateOfBirth;

            await _patients.UpdateAsync(patient);
            return OperationResult.Ok($"Patient '{patient.FullName}' was updated successfully.");
        }
        catch (Exception ex)
        {
            return OperationResult.Fail("The changes could not be saved. " + ex.Message);
        }
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var patient = await _patients.GetByIdAsync(id);
        if (patient is null)
        {
            return OperationResult.Fail($"Patient #{id} was not found. Nothing was deleted.");
        }

        if (await _patients.HasAppointmentsAsync(id))
        {
            return OperationResult.Fail($"'{patient.FullName}' still has appointments. Delete or cancel those appointments first.");
        }

        try
        {
            await _patients.DeleteAsync(id);
            return OperationResult.Ok($"Patient '{patient.FullName}' was deleted.");
        }
        catch (Exception ex)
        {
            return OperationResult.Fail("The patient could not be deleted. " + ex.Message);
        }
    }
}
