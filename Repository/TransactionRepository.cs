using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1;
using project.Interfaces;
using project.Models;
using project.Repository;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace project.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly AmazonCloneDBContext _context;

        public TransactionRepository(AmazonCloneDBContext context)
        {
            _context = context;
        }

        public Task AddAsync(System.Transactions.Transaction entity)
        {
            throw new NotImplementedException();
        }

        public Task<int> CountAsync()
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<System.Transactions.Transaction>> GetAllAsync(params Expression<Func<System.Transactions.Transaction, object>>[] includes)
        {
            throw new NotImplementedException();
        }

        public Task<List<System.Transactions.Transaction>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<System.Transactions.Transaction> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Transaction>> GetTransactionsByOrderIdAsync(int orderId)
        {
            return await _context.Transactions
                .Where(t => t.OrderID == orderId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Transaction>> GetTransactionsByPaymentIdAsync(int paymentId)
        {
            return await _context.Transactions
                .Where(t => t.PaymentID == paymentId)
                .ToListAsync();
        }


        public async Task InsertAsync(Transaction entity)
        {
            await _context.AddAsync(entity);
        }

        public Task UpdateAsync(System.Transactions.Transaction entity)
        {
            throw new NotImplementedException();
        }

        Task<IEnumerable<System.Transactions.Transaction>> ITransactionRepository.GetTransactionsByOrderIdAsync(int orderId)
        {
            throw new NotImplementedException();
        }

        Task<IEnumerable<System.Transactions.Transaction>> ITransactionRepository.GetTransactionsByPaymentIdAsync(int paymentId)
        {
            throw new NotImplementedException();
        }
    }
}
