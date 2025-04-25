using project.Interfaces;
using project.Models;

namespace project.Repository
{
    public class ProductImageRepository : GenericRepository<ProductImage>, IProductImageRepository
    {

        public ProductImageRepository(AmazonCloneDBContext _amazon) : base(_amazon)
        {

        }
    
    }
}
