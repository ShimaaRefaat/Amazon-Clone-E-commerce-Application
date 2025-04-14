using Microsoft.EntityFrameworkCore;
using project.Interfaces;
using project.Models;
using System.Linq.Expressions;

namespace project.Repository
{
    public class GenericRepository<T>: IGenericRepository<T> where T : class 
    {
       public AmazonCloneDBContext amazon;
       private readonly DbSet<T> _dbSet;

        public GenericRepository(AmazonCloneDBContext _amazon)
        {
            amazon = _amazon;
            _dbSet = _amazon.Set<T>();
        }
        public async Task AddAsync(T entity)
        {
            await amazon.Set<T>().AddAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            T entity =await amazon.Set<T>().FindAsync(id);
            amazon.Set<T>().Remove(entity);
        }

        public async Task<List<T>> GetAllAsync()
        {
              return  await amazon.Set<T>().AsNoTracking().ToListAsync().ConfigureAwait(false); ;
        }

        public async Task<List<T>> GetAllAsync(params Expression<Func<T, object>>[] includes)
        {
            var query = amazon.Set<T>().AsQueryable();
            foreach(var item in includes)
            {
                query = query.Include(item);
            }
            return await query.ToListAsync();
        }
        public async Task<T> GetByIdAsync(int id)
        {
            T entity = await amazon.Set<T>().FindAsync(id);
            return entity;

        }

        public async Task UpdateAsync(T entity)
        {
                amazon.Entry(entity).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
               await Task.CompletedTask;
        }

        public async Task<int> CountAsync()
        {
           return await  amazon.Set<T>().CountAsync();
        }
    }
}
