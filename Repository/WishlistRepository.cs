using Microsoft.EntityFrameworkCore;
using project.Interfaces;
using project.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace project.Repository
{
    public class WishlistRepository : GenericRepository<wishlist>, IWishlistRepository
    {
        public WishlistRepository(AmazonCloneDBContext _amazon) : base(_amazon) { }

        public async Task<wishlist> GetWishlistByCustomerIdAsync(string customerId)
        {
            return await amazon.wishlists
                .Include(w => w.Wishlisttems)
                .ThenInclude(wi => wi.Product)
                .FirstOrDefaultAsync(w => w.ApplicationUserId == customerId);
        }

        public async Task AddToWishlistAsync(string ApplicationUserId, int productId)
        {
            try
            {
                // Get the customer's wishlist
                var wishlist = await GetWishlistByCustomerIdAsync(ApplicationUserId);

                // If the wishlist doesn't exist, throw an exception (since the trigger should create it)
                if (wishlist == null)
                {
                    throw new Exception("Wishlist not found. Make sure the customer exists and the trigger is working.");
                }

                // Find the product
                var product = await amazon.Products.FindAsync(productId);
                if (product == null)
                {
                    throw new ArgumentException("Product not found.", nameof(productId));
                }

                // Check if the product is already in the wishlist
                var existingItem = wishlist.Wishlisttems.FirstOrDefault(wi => wi.ProductID == productId);

                if (existingItem != null)
                {
                    // If the product is already in the wishlist, do nothing (or update if needed)
                    // For example, you could update the quantity or other properties here
                    // existingItem.Quantity += 1; // If you have a quantity field
                }
                else
                {
                    // If the product is not in the wishlist, add it
                    var newItem = new Wishlisttem
                    {
                        ProductID = productId,
                        WishlistID = wishlist.wishlistID,
                        ImgCover = product.ImgCover // Optional: Include the product image
                    };
                    amazon.Wishlisttems.Add(newItem);
                }

                // Save changes to the database
                await amazon.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Log the inner exception for debugging
                var innerException = ex.InnerException?.Message ?? ex.Message;
                Console.WriteLine("Error occurred while adding to wishlist:");
                Console.WriteLine(innerException);
                throw; // Re-throw the exception to propagate it to the controller
            }
        }

        public async Task RemoveFromWishlistAsync(string ApplicationUserId, int productId)
        {
            var wishlist = await GetWishlistByCustomerIdAsync(ApplicationUserId);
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