using project.Models;
using project.Repository;

namespace project.UnitOfWorks
{
    public class UnitOfWork
    {
        AmazonCloneDBContext amazon;
        GenericRepository<Category> categoryRepo;
         CartRepository cartRepo;
        ReviewRepository reviewRepo;

        public UnitOfWork(AmazonCloneDBContext _amazon)
        {
            amazon = _amazon;
        }
        public GenericRepository<Category> CategoryRepo
        {
            get
            {
                if (categoryRepo == null)
                    categoryRepo = new GenericRepository<Category>(amazon);
                return categoryRepo;
            }
        }
        public CartRepository CartRepo
        {
            get
            {
                if (cartRepo == null)
                    cartRepo = new CartRepository(amazon);
                return cartRepo;
            }
        }

        public ReviewRepository ReviewRepo
        {
            get
            {
                return reviewRepo ??= new ReviewRepository(amazon);
            }
        }
        public void Save()
        {
            amazon.SaveChanges();
        }
    }
}