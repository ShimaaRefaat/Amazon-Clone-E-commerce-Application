using project.Models;

namespace project.Repository
{
    public class GenericRepository<Tentity> where Tentity : class
    {
       public AmazonCloneDBContext amazon;
        public GenericRepository(AmazonCloneDBContext _amazon)
        {
            amazon = _amazon;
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
