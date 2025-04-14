using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using project.Interfaces;
using project.Models;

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
        await _context.Payments.AddAsync(payment);
        await _context.SaveChangesAsync();

        // ✅ جلب الدفع مع `Order` بعد الحفظ
        return await _context.Payments
                             .Include(p => p.Order) // تحميل الطلب تلقائيًا مع الدفع
                             .FirstOrDefaultAsync(p => p.PaymentId == payment.PaymentId);
    }

    public async Task<IEnumerable<Payment>> GetPaymentsAsync()
    {
        return await _context.Payments.ToListAsync();
    }

    public async Task<Payment> GetPaymentByIdAsync(int id)
    {
        return await _context.Payments
                         .Include(p => p.Order) // ✅ تحميل الطلب تلقائيًا مع الدفع
                         .FirstOrDefaultAsync(p => p.PaymentId == id);
    }

    public async Task<bool> ProcessPaymentAsync(Payment payment)
    {
        _context.Payments.Update(payment);
        return await _context.SaveChangesAsync() > 0;
    }

    public Task<List<Payment>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<List<Payment>> GetAllAsync(params Expression<Func<Payment, object>>[] includes)
    {
        throw new NotImplementedException();
    }

    public Task<Payment> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task AddAsync(Payment entity)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(Payment entity)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<int> CountAsync()
    {
        throw new NotImplementedException();
    }
}
