using ClinicAppointmentPortal.Data;
using ClinicAppointmentPortal.Data.Entities;
using ClinicAppointmentPortal.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointmentPortal.Repositories;

/// <summary>All Payment database access lives here.</summary>
public class PaymentRepository : IPaymentRepository
{
    private readonly ClinicDbContext _context;

    public PaymentRepository(ClinicDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Payment payment)
    {
        _context.Payments.Add(payment);
        await _context.SaveChangesAsync();
    }

    public async Task<Payment?> GetByAppointmentAsync(int appointmentId)
    {
        return await _context.Payments
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.AppointmentId == appointmentId);
    }
}
