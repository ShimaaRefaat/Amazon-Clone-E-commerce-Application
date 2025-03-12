using project.Models;
using project.Repository;

namespace project.UnitOfWorks
{
    public class UnitOfWork
    {
        AmazonCloneDBContext amazon;
        GenericRepository<Category> categoryRepo;
        GenericRepository<Payment> paymentRepo;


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

        public GenericRepository<Payment> PaymentRepo
        {
            get
            {
                if (paymentRepo == null)
                    paymentRepo = new GenericRepository<Payment>(amazon);
                return paymentRepo;
            }
        }

        public void Save()
        {
            amazon.SaveChanges();
        }
    }
}