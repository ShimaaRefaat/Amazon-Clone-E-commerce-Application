using project.Models;

namespace project.Interfaces
{
    // ICartRepository.cs
    public interface IWishlistRepository : IGenericRepository<wishlist>
    {
        Task<wishlist> GetWishlistByCustomerIdAsync(string customerId);

        Task AddToWishlistAsync(string ApplicationUserId, int productId);

        Task RemoveFromWishlistAsync(string ApplicationUserId, int productId); 

        Task DeleteWishlistItemAsync(int wishlistItemId); 



    }

}
