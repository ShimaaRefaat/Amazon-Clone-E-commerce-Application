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
    }
}
