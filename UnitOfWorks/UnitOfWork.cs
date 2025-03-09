using project.Models;
using project.Repository;

namespace project.UnitOfWorks
{
    public class UnitOfWork
    {
        AmazonCloneDBContext amazon;
        GenericRepository<Category> categoryRepo;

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
        public void Save()
        {
            amazon.SaveChanges();
        }
    }
}