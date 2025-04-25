namespace project.Interfaces
{
    public interface IUnitOfWork
    {
        public ICategoryRepository CategoryRepository { get;  }
        public IProductRepository ProductRepository { get; }
        public ISubCategoryRepository SubCategoryRepository { get; }
        public IUserRepository UserRepository { get; }
        public ICartRepository CartRepository { get; }
        IProductImageRepository ProductImageRepository { get; }

        IReviewRepository ReviewRepository { get; }
        ITransactionRepository TransactionRepository { get; }
        IPaymentRepository PaymentRepository { get; }
        IShippingRepository ShippingRepository { get; }
        IWishlistRepository WishlistRepository { get; }
        IOrderRepository OrderRepository { get; }
        Task SaveAsync();

        


    }
}
