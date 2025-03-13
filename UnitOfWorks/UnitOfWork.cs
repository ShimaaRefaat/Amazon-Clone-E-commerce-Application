using AutoMapper;
using project.Models;
using project.Repository;

namespace project.UnitOfWorks
{
    public class UnitOfWork
    {
        AmazonCloneDBContext amazon;
        GenericRepository<Category> categoryRepo;
        WishlistRepository wishlistRepo;
        OrderRepository orderRepo;
        private GenericRepository<Wishlisttem> wishlistItemRepo;
        private GenericRepository<OrderItem> orderItemRepo;
        public UnitOfWork(AmazonCloneDBContext _amazon, WishlistRepository _wishlistRepo, OrderRepository _orderRepo)
        {
            amazon = _amazon;
            wishlistRepo = _wishlistRepo;
            orderRepo = _orderRepo;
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
        public WishlistRepository WishlistRepo
        {
            get { return wishlistRepo; }
        }

        public OrderRepository OrderRepo
        {
            get { return orderRepo; }
        }

        public GenericRepository<Wishlisttem> WishlistItemRepo
        {
            get
            {
                if (wishlistItemRepo == null)
                    wishlistItemRepo = new GenericRepository<Wishlisttem>(amazon);
                return wishlistItemRepo;
            }
        }

        public GenericRepository<OrderItem> OrderItemRepo
        {
            get
            {
                if (orderItemRepo == null)
                    orderItemRepo = new GenericRepository<OrderItem>(amazon);
                return orderItemRepo;
            }
        }
        public void Save()
        {
            amazon.SaveChanges();
        }
    }
}

        
        

       