using Microsoft.EntityFrameworkCore;
using project.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace project.Repository
{
    public class WishlistRepository : GenericRepository<wishlist>
    {
        public WishlistRepository(AmazonCloneDBContext _amazon) : base(_amazon) { }

        public async Task<wishlist> GetWishlistByCustomerIdAsync(int customerId)
        {
            return await amazon.wishlists
                .Include(w => w.Wishlisttems)
                .ThenInclude(wi => wi.Product)
                .FirstOrDefaultAsync(w => w.customerId == customerId);
        }

        public async Task AddToWishlistAsync(int customerId, int productId)
        {
            var wishlist = await GetWishlistByCustomerIdAsync(customerId);
            if (wishlist == null)
            {
                wishlist = new wishlist { customerId = customerId };
                Add(wishlist);
                await amazon.SaveChangesAsync();
            }

            var product = await amazon.Products.FindAsync(productId);
            if (product == null)
            {
                throw new ArgumentException("Product not found.", nameof(productId));
            }

            var existingItem = wishlist.Wishlisttems.FirstOrDefault(wi => wi.ProductID == productId);
            if (existingItem == null)
            {
                var newItem = new Wishlisttem
                {
                    ProductID = productId,
                    WishlistID = wishlist.wishlistID,
                    ImgCover = product.ImgCover
                };
                amazon.Wishlisttems.Add(newItem);
                await amazon.SaveChangesAsync();
            }
        }

        public async Task RemoveFromWishlistAsync(int customerId, int productId)
        {
            var wishlist = await GetWishlistByCustomerIdAsync(customerId);
            if (wishlist == null) return;

            var item = wishlist.Wishlisttems.FirstOrDefault(wi => wi.ProductID == productId);
            if (item != null)
            {
                amazon.Wishlisttems.Remove(item);
                await amazon.SaveChangesAsync();
            }
        }

        public async Task DeleteWishlistItemAsync(int wishlistItemId)
        {
            var wishlistItem = await amazon.Wishlisttems.FindAsync(wishlistItemId);
            if (wishlistItem != null)
            {
                amazon.Wishlisttems.Remove(wishlistItem);
                await amazon.SaveChangesAsync();
            }
        }
    }
}