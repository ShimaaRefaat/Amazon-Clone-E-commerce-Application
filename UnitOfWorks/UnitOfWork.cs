using project.Interfaces;
using project.Models;
using project.Repositories;
using project.Repository;

namespace project.UnitOfWorks
{
    public class UnitOfWork : IUnitOfWork
    {

        private readonly AmazonCloneDBContext amazon;
        //private GenericRepository<Category> categoryRepo;
        //private GenericRepository<ApplicationUser> userRepo;
        //private GenericRepository<Payment> paymentRepo;
        //private GenericRepository<Transaction> transactionRepo;
        //private GenericRepository<Cart> cartRepository;
        private GenericRepository<Category> categoryRepo;
        private GenericRepository<Transaction> transactionRepo;
        private GenericRepository<Cart> cartRepository;
        private IWishlistRepository wishlistRepo;


        private IPaymentRepository _paymentRepository;
        private IShippingRepository _shippingRepository;
        private IOrderRepository _orderRepository;
        private ITransactionRepository _transactionRepository;
        private IReviewRepository _reviewRepository;







        public OrderRepository orderRepo;
       public CartRepository cartRepo;
      public  ReviewRepository reviewRepo;
        private GenericRepository<Wishlisttem> wishlistItemRepo;
        private GenericRepository<OrderItem> orderItemRepo;
        public UnitOfWork(AmazonCloneDBContext _amazon, WishlistRepository _wishlistRepo, OrderRepository _orderRepo, ReviewRepository _reviewRepo)

        {
            amazon = _amazon;
            wishlistRepo = _wishlistRepo;
            orderRepo = _orderRepo;
            reviewRepo = _reviewRepo;
        }
        public AmazonCloneDBContext AmazonContext => amazon;
        public ICategoryRepository CategoryRepository => _categoryRepository ??= new CategoryRepository(amazon);
        public IProductRepository ProductRepository => _productRepository ??= new ProductRepository(amazon);
        public IUserRepository UserRepository => _userRepository ??= new UserRepository(amazon);
        public IProductImageRepository ProductImageRepository => _productImageRepository ??= new ProductImageRepository(amazon);    

        public ISubCategoryRepository SubCategoryRepository => _subCategoryRepository ??= new SubCategoryRepository(amazon);

        public ITransactionRepository TransactionRepository
           => _transactionRepository ??= new TransactionRepository(amazon);

        public IShippingRepository ShippingRepository
            => _shippingRepository ??= new ShippingRepository(amazon);

        public IPaymentRepository PaymentRepository
            => _paymentRepository ??= new PaymentRepository(amazon);

        public ICartRepository CartRepository => cartRepo ??= new CartRepository(amazon);
       


        public IWishlistRepository WishlistRepository
    => wishlistRepo ??= new WishlistRepository(amazon);




        public IOrderRepository OrderRepository
            => _orderRepository ??= new OrderRepository(amazon);
        public IReviewRepository ReviewRepository => reviewRepo ??= new ReviewRepository(amazon);

        private ICategoryRepository _categoryRepository;
        private IProductRepository _productRepository;
        private ISubCategoryRepository _subCategoryRepository;
        private IUserRepository _userRepository;
        private IProductImageRepository _productImageRepository;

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

