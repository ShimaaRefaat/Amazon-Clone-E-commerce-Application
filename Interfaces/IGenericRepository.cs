using System.Linq.Expressions;

namespace project.Interfaces
{
    public interface IGenericRepository<T> where T : class //, IEntityWithName
    {
         Task<List<T>> GetAllAsync();
        Task<List<T>> GetAllAsync(params Expression<Func<T, object>>[] includes);
        //Task<T> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes);


        Task<T> GetByIdAsync(int id);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id);

    }
}
