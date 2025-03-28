using Microsoft.EntityFrameworkCore;
using project.Interfaces;
using project.Models;

namespace project.Repository
{
    public class SubCategoryRepository : GenericRepository<SubCategory>, ISubCategoryRepository
    {
        public SubCategoryRepository(AmazonCloneDBContext _amazon) : base(_amazon)
        {
        }

        public async Task<List<SubCategory>> GetByCategoryAsync(string Category)
        {
            List<SubCategory> subCategories = await amazon.SubCategories.Where(x => x.Category.CategoryName.Contains(Category)).ToListAsync();
            return subCategories;
        }

        public async Task<List<SubCategory>> GetByNamedAsync(string name)
        {
            List<SubCategory> subCategories = await amazon.SubCategories.Where(x => x.title.Contains(name)).ToListAsync();
            return subCategories;
        }

       
    } 
    
}
