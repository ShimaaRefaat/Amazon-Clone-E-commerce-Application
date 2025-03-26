using Microsoft.EntityFrameworkCore;
using project.Models;
using project.Repository;

public class PaymentRepository : IPaymentRepository
{
    private readonly AmazonCloneDBContext _context;

    public PaymentRepository(AmazonCloneDBContext context)
    {
        _context = context;
    }

    public async Task<Payment> CreatePaymentAsync(Payment payment)
    {
        await _context.Payments.AddAsync(payment);
        await _context.SaveChangesAsync();
        return payment;
    }

    public async Task<IEnumerable<Payment>> GetPaymentsAsync()
    {
        return await _context.Payments.ToListAsync();
    }

    public async Task<Payment> GetPaymentByIdAsync(int id)
    {
        return await _context.Payments.FindAsync(id);
    }

    public async Task<bool> ProcessPaymentAsync(Payment payment)
    {
        _context.Payments.Update(payment);
        return await _context.SaveChangesAsync() > 0;
    }
}
