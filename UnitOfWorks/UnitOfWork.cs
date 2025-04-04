using project.Interfaces;
using project.Models;
using project.Repositories;
using project.Repository;

namespace project.UnitOfWorks
{
    public class UnitOfWork : IUnitOfWork
    {

        private readonly AmazonCloneDBContext amazon;
        private GenericRepository<Category> categoryRepo;
        private GenericRepository<Payment> paymentRepo;
        private GenericRepository<Transaction> transactionRepo;

        private IPaymentRepository _paymentRepository;
        private IShippingRepository _shippingRepository;
        private IOrderRepository _orderRepository;
        private ITransactionRepository _transactionRepository;





     public   WishlistRepository wishlistRepo;
       public OrderRepository orderRepo;
       public CartRepository cartRepo;
      public  ReviewRepository reviewRepo;
        private GenericRepository<Wishlisttem> wishlistItemRepo;
        private GenericRepository<OrderItem> orderItemRepo;
        public UnitOfWork(AmazonCloneDBContext _amazon, WishlistRepository _wishlistRepo, OrderRepository _orderRepo)

        {
            amazon = _amazon;
            wishlistRepo = _wishlistRepo;
            orderRepo = _orderRepo;
        }
       
        public ICategoryRepository CategoryRepository => _categoryRepository ??= new CategoryRepository(amazon);
        public IProductRepository ProductRepository => _productRepository ??= new ProductRepository(amazon);

        public ISubCategoryRepository SubCategoryRepository => _subCategoryRepository ??= new SubCategoryRepository(amazon);

        public ITransactionRepository TransactionRepository
           => _transactionRepository ??= new TransactionRepository(amazon);

        public IShippingRepository ShippingRepository
            => _shippingRepository ??= new ShippingRepository(amazon);

        public IPaymentRepository PaymentRepository
            => _paymentRepository ??= new PaymentRepository(amazon);

        //public IOrderRepository OrderRepository
        //    => _orderRepository ??= new OrderRepository(amazon);

        private ICategoryRepository _categoryRepository;
        private IProductRepository _productRepository;
        private ISubCategoryRepository _subCategoryRepository;

        public async Task SaveAsync()
        {
            await amazon.SaveChangesAsync();
        }

        public Task<int> CompleteAsync()
        {
            throw new NotImplementedException();
        }
    }
}

