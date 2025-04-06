using Microsoft.EntityFrameworkCore;
using project.Interfaces;
using project.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace project.Repository
{
    public class CartRepository : GenericRepository<Cart>, ICartRepository
    {
        public CartRepository(AmazonCloneDBContext _amazon) : base(_amazon) { }

        public async Task<Cart> GetCartByUserIdAsync(string applicationUserId)
        {
            var cart = await amazon.Carts
                .Include(c => c.CartItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.ApplicationUserId == applicationUserId);

            if (cart == null) return null;

            bool changesMade = false;

            foreach (var item in cart.CartItems.ToList()) // استخدام ToList() لتجنب التعديل أثناء التكرار
            {
                if (item.Product.StockQuantity == 0)
                {
                    // حذف المنتج من العربة إذا نفد المخزون
                    amazon.CartItems.Remove(item);
                    changesMade = true;
                }
                else if (item.Quantity > item.Product.StockQuantity)
                {
                    // تقليل الكمية لتتناسب مع المخزون المتاح
                    item.Quantity = item.Product.StockQuantity;
                    amazon.Entry(item).State = EntityState.Modified;
                    changesMade = true;
                }
            }

            if (changesMade)
            {
                await amazon.SaveChangesAsync();
            }

            return cart;
        }

        public async Task AddToCartAsync(string applicationUserId, int productId)
        {
            var cart = await GetCartByUserIdAsync(applicationUserId);
            if (cart == null)
            {
                throw new Exception("Cart not found. Make sure the user exists and the trigger is working.");
            }

            var product = await amazon.Products.FindAsync(productId);
            if (product == null)
            {
                throw new ArgumentException("Product not found.", nameof(productId));
            }

            var existingItem = await amazon.CartItems
                .FirstOrDefaultAsync(i => i.ProductID == productId && i.CartID == cart.CartID);

            if (existingItem != null)
            {
                if (existingItem.Quantity + 1 > product.StockQuantity)
                {
                    throw new Exception("Out of stock. You cannot add more than the available stock.");
                }

                existingItem.Quantity += 1;
                amazon.Entry(existingItem).State = EntityState.Modified;
            }
            else
            {
                if (product.StockQuantity < 1)
                {
                    throw new Exception("Out of stock. This product is no longer available.");
                }

                var newItem = new CartItem
                {
                    ProductID = productId,
                    Quantity = 1,
                    Price = product.Price,
                    ImgCover = product.ImgCover,
                    CartID = cart.CartID
                };
                amazon.CartItems.Add(newItem);
            }

            await amazon.SaveChangesAsync();
        }

        public async Task RemoveFromCartAsync(string applicationUserId, int productId)
        {
            var cart = await GetCartByUserIdAsync(applicationUserId);
            if (cart == null) return;

            var item = await amazon.CartItems
                .FirstOrDefaultAsync(i => i.ProductID == productId && i.CartID == cart.CartID);

            if (item != null)
            {
                item.Quantity--;
                if (item.Quantity <= 0)
                {
                    amazon.CartItems.Remove(item);
                }
            }

            await amazon.SaveChangesAsync();
        }
    }
}
