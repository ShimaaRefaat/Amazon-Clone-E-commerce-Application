using System.Transactions;

namespace project.Interfaces
{
    public interface ITransactionRepository : IGenericRepository<Transaction>
    {
        Task<IEnumerable<Transaction>> GetTransactionsByOrderIdAsync(int orderId);
        Task<IEnumerable<Transaction>> GetTransactionsByPaymentIdAsync(int paymentId);
        Task InsertAsync(Models.Transaction entity);
    }
}
