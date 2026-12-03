using ClinicAppointmentPortal.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointmentPortal.Data;

/// <summary>
/// Applies EF Core migrations automatically on start-up (Code First) and
/// seeds demo data the first time the database is created, so the lab
/// demonstration works out of the box.
/// </summary>
public static class DbSeeder
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<ClinicDbContext>();
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

        logger.LogInformation("Applying EF Core migrations (creates the database if it does not exist)...");
        await context.Database.MigrateAsync();

        if (await context.Doctors.AnyAsync())
        {
            logger.LogInformation("Database already contains data - skipping seeding.");
            return;
        }

        logger.LogInformation("Seeding demo data (doctors, patients, appointments, payments)...");
        await SeedDemoDataAsync(context);
        logger.LogInformation("Seeding completed.");
    }

    /// <summary>Inserts demo rows. Dates are relative to today so the
    /// date-range report and status filters always have data to show.</summary>
    public static async Task SeedDemoDataAsync(ClinicDbContext context)
    {
        var doctors = new[]
        {
            new Doctor { FullName = "Dr. Ayesha Khan",  Specialization = "General Physician", ConsultationFee = 1500m },
            new Doctor { FullName = "Dr. Bilal Ahmed",  Specialization = "Cardiologist",      ConsultationFee = 3000m },
            new Doctor { FullName = "Dr. Sana Malik",   Specialization = "Dermatologist",     ConsultationFee = 2000m },
            new Doctor { FullName = "Dr. Usman Raza",   Specialization = "Pediatrician",      ConsultationFee = 1800m }
        };

        var patients = new[]
        {
            new Patient { FullName = "Ali Hassan",    Phone = "0300-1234567", Email = "ali.hassan@example.com",    DateOfBirth = new DateOnly(1990, 5, 14) },
            new Patient { FullName = "Fatima Noor",   Phone = "0321-7654321", Email = "fatima.noor@example.com",   DateOfBirth = new DateOnly(1995, 11, 2) },
            new Patient { FullName = "Zainab Tariq",  Phone = "0333-2223334", Email = null,                        DateOfBirth = new DateOnly(1988, 3, 27) },
            new Patient { FullName = "Omar Farooq",   Phone = "0345-9998887", Email = "omar.farooq@example.com",   DateOfBirth = new DateOnly(2001, 7, 19) },
            new Patient { FullName = "Hira Shahid",   Phone = "0311-4567890", Email = "hira.shahid@example.com",   DateOfBirth = new DateOnly(1993, 1, 8) },
            new Patient { FullName = "Ahmed Raza",    Phone = "0301-8887776", Email = null,                        DateOfBirth = new DateOnly(1985, 9, 30) }
        };

        context.Doctors.AddRange(doctors);
        context.Patients.AddRange(patients);
        await context.SaveChangesAsync();

        var today = DateTime.Today;

        var appointments = new[]
        {
            new Appointment { Patient = patients[0], Doctor = doctors[0], AppointmentDate = today.AddHours(10.5),                       Reason = "Fever and body aches",        Status = AppointmentStatus.Scheduled },
            new Appointment { Patient = patients[1], Doctor = doctors[1], AppointmentDate = today.AddDays(-1).AddHours(9),              Reason = "Chest pain follow-up",        Status = AppointmentStatus.Completed  },
            new Appointment { Patient = patients[2], Doctor = doctors[2], AppointmentDate = today.AddDays(-2).AddHours(15),             Reason = "Skin allergy",                Status = AppointmentStatus.Cancelled  },
            new Appointment { Patient = patients[3], Doctor = doctors[3], AppointmentDate = today.AddDays(2).AddHours(11),              Reason = "Routine check-up",            Status = AppointmentStatus.Scheduled  },
            new Appointment { Patient = patients[4], Doctor = doctors[0], AppointmentDate = today.AddDays(3).AddHours(14),              Reason = "Migraine consultation",       Status = AppointmentStatus.Scheduled  },
            new Appointment { Patient = patients[5], Doctor = doctors[1], AppointmentDate = today.AddDays(-7).AddHours(16.5),           Reason = "Blood pressure review",       Status = AppointmentStatus.Completed  },
            new Appointment { Patient = patients[0], Doctor = doctors[2], AppointmentDate = today.AddDays(-1).AddHours(12),             Reason = "Rash on arms",                Status = AppointmentStatus.Completed  }
        };

        context.Appointments.AddRange(appointments);
        await context.SaveChangesAsync();

        // A payment record for every appointment that was not cancelled -
        // the same rows the BookingService transaction creates for new bookings.
        var payments = appointments
            .Where(a => a.Status != AppointmentStatus.Cancelled)
            .Select(a => new Payment
            {
                AppointmentId = a.AppointmentId,
                Amount = a.Doctor.ConsultationFee,
                PaidOn = a.AppointmentDate,
                Method = PaymentMethod.Cash
            })
            .ToList();

        context.Payments.AddRange(payments);
        await context.SaveChangesAsync();
    }
}
