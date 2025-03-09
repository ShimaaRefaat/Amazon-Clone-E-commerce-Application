using project.Models;

namespace project.Repository
{
    public class CategoryRepository : GenericRepository<Category>
    {
     
        public CategoryRepository(AmazonCloneDBContext _amazon):base(_amazon)
        {
        }
        public Category GetById(int id)
        {
            return amazon.Categories.FirstOrDefault(n => n.CategoryID == id);
        }

    }
}
