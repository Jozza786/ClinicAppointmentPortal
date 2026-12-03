using ClinicAppointmentPortal.Data;
using ClinicAppointmentPortal.Data.Entities;
using ClinicAppointmentPortal.Models;
using ClinicAppointmentPortal.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointmentPortal.Repositories;

/// <summary>All Doctor database access lives here.</summary>
public class DoctorRepository : IDoctorRepository
{
    private readonly ClinicDbContext _context;

    public DoctorRepository(ClinicDbContext context)
    {
        _context = context;
    }

    public async Task<List<Doctor>> GetAllAsync()
    {
        return await _context.Doctors
            .AsNoTracking()
            .OrderBy(d => d.FullName)
            .ToListAsync();
    }

    // Q4 LINQ projection: build a summary object directly in the query -
    // only the needed columns are fetched (Select + Count subquery).
    public async Task<List<DoctorListItem>> GetAllWithAppointmentCountsAsync()
    {
        return await _context.Doctors
            .AsNoTracking()
            .OrderBy(d => d.FullName)
            .Select(d => new DoctorListItem
            {
                DoctorId = d.DoctorId,
                FullName = d.FullName,
                Specialization = d.Specialization,
                ConsultationFee = d.ConsultationFee,
                AppointmentCount = d.Appointments.Count(a => a.Status != AppointmentStatus.Cancelled)
            })
            .ToListAsync();
    }

    public async Task<Doctor?> GetByIdAsync(int id)
    {
        // Tracked - used inside the booking transaction.
        return await _context.Doctors.FirstOrDefaultAsync(d => d.DoctorId == id);
    }

    public async Task AddAsync(Doctor doctor)
    {
        _context.Doctors.Add(doctor);
        await _context.SaveChangesAsync();
    }
}
