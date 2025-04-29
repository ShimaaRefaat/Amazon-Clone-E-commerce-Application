using Microsoft.EntityFrameworkCore;
using project.Interfaces;
using project.Models;

namespace project.Repository
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository 
    {
     
        public CategoryRepository(AmazonCloneDBContext _amazon):base(_amazon)
        {
        }
        
        public async Task<List<Category>> GetByNamedAsync(string name)
        {
            List<Category> categories = await amazon.Categories.Where(x => x.CategoryName.Contains(name)).ToListAsync();
            return categories;
        }

        public async Task<List<Category>> GetCategoryDetails()
        {
            return await amazon.Categories.Include(sc => sc.SubCategories).ToListAsync();
        }

    }
}
