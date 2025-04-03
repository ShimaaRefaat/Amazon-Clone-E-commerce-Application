namespace project.Interfaces
{
    public interface IUnitOfWork
    {
        public ICategoryRepository CategoryRepository { get;  }
        public IProductRepository ProductRepository { get; }
        public ISubCategoryRepository SubCategoryRepository { get; }
        ITransactionRepository TransactionRepository { get; }
        IPaymentRepository PaymentRepository { get; }
        IShippingRepository ShippingRepository { get; }
        //IOrderRepository OrderRepository { get; }
        Task SaveAsync();

        


    }
}
