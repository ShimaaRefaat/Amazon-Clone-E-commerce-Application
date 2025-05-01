using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1;
using project.Interfaces;
using project.Models;

public class PaymentRepository : IPaymentRepository
{
    private readonly AmazonCloneDBContext _context;
    private readonly DbSet<Payment> _dbSet;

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
    public async Task<Payment?> GetPaymentByOrderIdAsync(int orderId)
    {
        return await _context.Payments
            .FirstOrDefaultAsync(p => p.OrderID == orderId);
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
    public async Task InsertAsync(Payment entity)
    {
        await _context.AddAsync(entity);
    }


    public async Task<List<Payment>> GetAllAsync(params Expression<Func<Payment, object>>[] includes)
    {
        return await _context.Set<Payment>().ToListAsync();
    }
    public async Task<Payment> GetByIdAsync(int id)
    {
        return await _context.Payments
                             .Include(p => p.Order) // لو بتحب تضمّن الطلب
                             .FirstOrDefaultAsync(p => p.PaymentId == id);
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
    public void Update(Payment entity)
    {
        _context.Set<Payment>().Attach(entity);
        _context.Entry(entity).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
    }

    async Task IPaymentRepository.Update(Payment entity)
    {
        _context.Set<Payment>().Attach(entity);
        _context.Entry(entity).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
    }

    public async Task<List<Payment>> GetAllAsync()
    {
        return await _context.Payments.ToListAsync();
    }
    public Task<int> CountAsync()
    {
        throw new NotImplementedException();
    }
    async public Task Save()
    {
        _context.SaveChanges();
    }

    public async Task<Payment> GetPaymentByPayPalIdAsync(string payPalPaymentId)
    {
        return await _context.Payments
            .Include(p => p.Transactions)
            .FirstOrDefaultAsync(p => p.Transactions.Any(t => t.PayPalPaymentId == payPalPaymentId));
    }
    public async Task<Payment> GetPaymentByPayPalToken(string token)
    {
        return await _context.Payments
            .FirstOrDefaultAsync(p => p.PayPalToken == token);
    }

    public async Task<Payment> GetPaymentByPayPalId(string payPalPaymentId)
    {
        return await _context.Payments
            .FirstOrDefaultAsync(p => p.PayPalPaymentId == payPalPaymentId);
    }
}
