using Microsoft.EntityFrameworkCore;
using project.Interfaces;
using project.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace project.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly AmazonCloneDBContext _context;
        public async Task InsertAsync(Transaction entity)  // أضفنا الدالة هنا
        {
            await _context.Transactions.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public TransactionRepository(AmazonCloneDBContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Transaction>> GetAllAsync()
        {
            return await _context.Transactions
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Transaction> GetByIdAsync(int id)
        {
            return await _context.Transactions.FindAsync(id);
        }

        public async Task<Transaction> GetByPayPalPaymentIdAsync(string payPalPaymentId)
        {
            return await _context.Transactions
                .FirstOrDefaultAsync(t => t.PayPalPaymentId == payPalPaymentId);
        }

        public void Update(Transaction entity)
        {
            _context.Set<Transaction>().Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
        }

        public async Task<Transaction> GetByOrderIdAsync(int orderId)
        {
            return await _context.Transactions
                .FirstOrDefaultAsync(t => t.OrderID == orderId);
        }

     
    }


}
