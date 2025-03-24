using project.Models;
using project.Repository;

namespace project.UnitOfWorks
{
    public class UnitOfWork
    {
        private readonly AmazonCloneDBContext amazon;
        private GenericRepository<Category> categoryRepo;
        private GenericRepository<Payment> paymentRepo;
        private GenericRepository<Transaction> transactionRepo;
        private GenericRepository<Order> orderRepo; // ✅ تم إضافة OrderRepo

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

        public GenericRepository<Transaction> TransactionRepo
        {
            get
            {
                if (transactionRepo == null)
                    transactionRepo = new GenericRepository<Transaction>(amazon);
                return transactionRepo;
            }
        }

        public GenericRepository<Order> OrderRepo // ✅ تم إضافة OrderRepo
        {
            get
            {
                if (orderRepo == null)
                    orderRepo = new GenericRepository<Order>(amazon);
                return orderRepo;
            }
        }

        public void Save()
        {
            amazon.SaveChanges();
        }
    }
}
