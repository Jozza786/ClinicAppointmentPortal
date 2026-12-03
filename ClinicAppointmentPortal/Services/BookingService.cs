using ClinicAppointmentPortal.Data;
using ClinicAppointmentPortal.Data.Entities;
using ClinicAppointmentPortal.Models;
using ClinicAppointmentPortal.Repositories.Interfaces;
using ClinicAppointmentPortal.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointmentPortal.Services;


public class BookingService : IBookingService
{
    private readonly ClinicDbContext _context;              // same scoped context as the repositories below
    private readonly IPatientRepository _patients;
    private readonly IDoctorRepository _doctors;
    private readonly IAppointmentRepository _appointments;
    private readonly IPaymentRepository _payments;

    public BookingService(
        ClinicDbContext context,
        IPatientRepository patients,
        IDoctorRepository doctors,
        IAppointmentRepository appointments,
        IPaymentRepository payments)
    {
        _context = context;
        _patients = patients;
        _doctors = doctors;
        _appointments = appointments;
        _payments = payments;
    }

    public async Task<BookingResult> BookAppointmentWithPaymentAsync(BookingFormModel request)
    {
        // Basic validation before opening the transaction.
        if (request.AppointmentDate < DateTime.Now.AddMinutes(-5))
        {
            return BookingResult.Fail("The appointment date must be today or a future date.");
        }

        var patient = await _patients.GetByIdAsync(request.PatientId);
        if (patient is null)
        {
            return BookingResult.Fail("The selected patient does not exist (it may have been deleted). Please refresh and try again.");
        }

        var doctor = await _doctors.GetByIdAsync(request.DoctorId);
        if (doctor is null)
        {
            return BookingResult.Fail("The selected doctor does not exist. Please refresh and try again.");
        }

        Appointment? appointment = null;

        // ---- Begin transaction ----
        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            // Step 1: create the appointment.
            appointment = new Appointment
            {
                PatientId = patient.PatientId,
                DoctorId = doctor.DoctorId,
                AppointmentDate = request.AppointmentDate,
                Reason = request.Reason.Trim(),
                Status = AppointmentStatus.Scheduled
            };
            await _appointments.AddAsync(appointment);   // SaveChanges (inside transaction)

            // Demo switch (Q5 rollback): fail AFTER the appointment was saved.
            if (request.SimulatePaymentFailure)
            {
                throw new InvalidOperationException(
                    "Simulated payment failure: the payment could not be recorded, so the whole booking is rolled back.");
            }

            // Step 2: record the payment for the same booking.
            var payment = new Payment
            {
                AppointmentId = appointment.AppointmentId,
                Amount = doctor.ConsultationFee,
                PaidOn = DateTime.Now,
                Method = request.Method
            };
            await _payments.AddAsync(payment);           // SaveChanges (inside transaction)

            // ---- Commit: both rows are now saved together ----
            await transaction.CommitAsync();

            return BookingResult.Ok(
                appointment.AppointmentId,
                payment.PaymentId,
                payment.Amount,
                $"Appointment #{appointment.AppointmentId} booked for {patient.FullName} with {doctor.FullName}. " +
                $"Payment #{payment.PaymentId} of Rs. {payment.Amount:N2} ({request.Method}) recorded. " +
                "Both records were committed together in ONE transaction.");
        }
        catch (Exception ex)
        {
            // ---- Rollback: neither row reaches the database ----
            try
            {
                await transaction.RollbackAsync();
            }
            catch
            {
                // If the connection broke, the transaction is already gone.
            }

            // Remove the half-created appointment from the change tracker so
            // the context cache stays consistent with the database.
            if (appointment is not null)
            {
                _context.Entry(appointment).State = EntityState.Detached;
            }

            return BookingResult.Fail("Transaction rolled back - nothing was saved. " + ex.Message);
        }
    }
}
