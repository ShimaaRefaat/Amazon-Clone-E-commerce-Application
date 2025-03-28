using project.Interfaces;
using project.Models;
using project.Repository;

namespace project.UnitOfWorks
{
    public class UnitOfWork : IUnitOfWork
    {

        private readonly AmazonCloneDBContext amazon;
        private GenericRepository<Category> categoryRepo;
        private GenericRepository<Payment> paymentRepo;
        private GenericRepository<Transaction> transactionRepo;
        

       

       
        WishlistRepository wishlistRepo;
        OrderRepository orderRepo;
        CartRepository cartRepo;
        ReviewRepository reviewRepo;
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

