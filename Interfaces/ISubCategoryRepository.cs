using project.Models;

namespace project.Interfaces
{
    public interface ISubCategoryRepository: IGenericRepository<SubCategory>   
    {
     public Task<List<SubCategory>> GetByNamedAsync(string name);
        public Task<List<SubCategory>> GetByCategoryAsync(string Category);


    }
}
