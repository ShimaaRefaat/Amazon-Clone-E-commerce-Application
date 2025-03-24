using Microsoft.EntityFrameworkCore;
using project.Models;

namespace project.Repository
{
    public class GenericRepository<Tentity> where Tentity : class
    {
       public AmazonCloneDBContext amazon;
       private readonly DbSet<Tentity> _dbSet;

        public GenericRepository(AmazonCloneDBContext _amazon)
        {
            amazon = _amazon;
            _dbSet = _amazon.Set<Tentity>();
        }

        public async Task<IEnumerable<Tentity>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }



        public async Task<Tentity> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task InsertAsync(Tentity entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public List<Tentity> GetAll() { 
         return  amazon.Set<Tentity>().ToList();
        }

      


        public void Add(Tentity entity)
        {
            amazon.Set<Tentity>().Add(entity);
        }
        public void Update(Tentity entity)
        {
            amazon.Set<Tentity>().Attach(entity);
            amazon.Entry(entity).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
        }

        public void Delete(int id)
        {
            Tentity entity = amazon.Set<Tentity>().Find(id);
            amazon.Set<Tentity>().Remove(entity);
        }

        public Tentity GetById(int id)
        {
            return amazon.Set<Tentity>().Find(id);
        }
    }
}
