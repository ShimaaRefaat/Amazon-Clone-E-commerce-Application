using project.Models;

namespace project.Interfaces
{
    // ICartRepository.cs
    public interface ICartRepository : IGenericRepository<Cart>
    {
        public Task<Cart> GetCartByUserIdAsync(string applicationUserId);
        public Task AddToCartAsync(string applicationUserId, int productId);
        public Task RemoveFromCartAsync(string applicationUserId, int productId);
    }

}
