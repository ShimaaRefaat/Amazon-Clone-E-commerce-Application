using project.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace project.Interfaces
{
    public interface ITransactionRepository
    {
        Task<IEnumerable<Transaction>> GetAllAsync();
        Task<Transaction> GetByIdAsync(int id);
        Task InsertAsync(Transaction entity);
        Task<Transaction> GetByPayPalPaymentIdAsync(string payPalPaymentId);
        void Update(Transaction transaction);
        Task<Transaction> GetByOrderIdAsync(int orderId);



    }
}
