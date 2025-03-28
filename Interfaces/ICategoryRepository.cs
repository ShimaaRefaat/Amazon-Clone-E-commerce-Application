using project.Models;

namespace project.Interfaces
{
    public interface ICategoryRepository : IGenericRepository<Category>  
    {
     
      public  Task<List<Category>> GetByNamedAsync(string name);

    }
}
