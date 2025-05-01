using Microsoft.AspNetCore.Mvc;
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
                        .ThenInclude(p => p.Deal)
                .FirstOrDefaultAsync(c => c.ApplicationUserId == applicationUserId);

            if (cart == null)
            {
                var userExists = await amazon.Users.AnyAsync(u => u.Id == applicationUserId);
                if (!userExists)
                {
                    throw new Exception("User not found. Cannot create cart.");
                }

                cart = new Cart { ApplicationUserId = applicationUserId };
                amazon.Carts.Add(cart);
                await amazon.SaveChangesAsync();

                cart = await amazon.Carts
                    .Include(c => c.CartItems)
                        .ThenInclude(i => i.Product)
                            .ThenInclude(p => p.Deal)
                    .FirstOrDefaultAsync(c => c.ApplicationUserId == applicationUserId);
            }

            bool changesMade = false;

            foreach (var item in cart.CartItems.ToList())
            {
                if (item.Product.StockQuantity == 0)
                {
                    amazon.CartItems.Remove(item);
                    changesMade = true;
                }
                else if (item.Quantity > item.Product.StockQuantity)
                {
                    item.Quantity = item.Product.StockQuantity;
                    amazon.Entry(item).State = EntityState.Modified;
                    changesMade = true;
                }

 
               // حساب الخصم إن وُجد
                if (item.Product.Deal != null)
                {
                    var now = DateTime.UtcNow;
                    if (item.Product.Deal.StartDate <= now && item.Product.Deal.EndDate >= now)
                    {
                        var discount = item.Product.Price * (item.Product.Deal.DiscountPercentage / 100);
                        var discountedPrice = item.Product.Price - discount;
                        item.Product.Price = discountedPrice;
                    }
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
            var product = await amazon.Products.FindAsync(productId);

            if (product == null)
            {
                throw new ArgumentException("Product not found.", nameof(productId));
            }

            var maxAllowedQuantity = product.StockQuantity / 2;

            if (maxAllowedQuantity < 1)
            {
                throw new Exception("This product is limited and cannot be added to the cart.");
            }

            var existingItem = cart.CartItems.FirstOrDefault(i => i.ProductID == productId);

            if (existingItem != null)
            {
                if (existingItem.Quantity + 1 > maxAllowedQuantity)
                {
                    throw new Exception($"Limit exceeded. You cannot add more than {maxAllowedQuantity} of this product.");
                }
                existingItem.Quantity += 1;
                amazon.Entry(existingItem).State = EntityState.Modified;
            }
            else
            {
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



        public async Task IncreaseQuantityAsync(string applicationUserId, int productId)
        {
            var cart = await GetCartByUserIdAsync(applicationUserId);
            var product = await amazon.Products.FindAsync(productId);

            if (product == null)
            {
                throw new ArgumentException("Product not found.", nameof(productId));
            }

            var maxAllowedQuantity = product.StockQuantity / 2;

            if (maxAllowedQuantity < 1)
            {
                throw new Exception("This product is limited and cannot be increased in the cart.");
            }

            var existingItem = cart.CartItems.FirstOrDefault(i => i.ProductID == productId);

            if (existingItem == null)
            {
                throw new Exception("Product not found in cart.");
            }

            if (existingItem.Quantity + 1 > maxAllowedQuantity)
            {
                throw new Exception($"Limit exceeded. You cannot add more than {maxAllowedQuantity} of this product.");
            }

            existingItem.Quantity += 1;
            amazon.Entry(existingItem).State = EntityState.Modified;
            await amazon.SaveChangesAsync();
        }


        public async Task DecreaseQuantityAsync(string applicationUserId, int productId)
        {
            var cart = await GetCartByUserIdAsync(applicationUserId);
            var item = cart.CartItems.FirstOrDefault(i => i.ProductID == productId);

            if (item == null)
            {
                throw new Exception("Product not found in cart.");
            }

            if (item.Quantity > 1)
            {
                item.Quantity--;
                amazon.Entry(item).State = EntityState.Modified;
            }
            else
            {
                amazon.CartItems.Remove(item);
            }

            await amazon.SaveChangesAsync();
        }




        public async Task RemoveFromCartAsync(string applicationUserId, int productId)
        {
            var cart = await GetCartByUserIdAsync(applicationUserId);
            var item = cart.CartItems.FirstOrDefault(i => i.ProductID == productId);

            if (item != null)
            {
                amazon.CartItems.Remove(item);
                await amazon.SaveChangesAsync();
            }
        }

        public async Task MergeGuestCartWithUserCart(string guestCartId, string userId)
        {
            var guestCart = await amazon.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.CartID.ToString() == guestCartId);

            if (guestCart == null) return;

            var userCart = await GetCartByUserIdAsync(userId);

            foreach (var guestItem in guestCart.CartItems.ToList())
            {
                var existingItem = userCart.CartItems.FirstOrDefault(i => i.ProductID == guestItem.ProductID);

                if (existingItem != null)
                {
                    // التحقق من عدم تجاوز الكمية المتاحة
                    var product = await amazon.Products.FindAsync(guestItem.ProductID);
                    if (product != null && existingItem.Quantity + guestItem.Quantity <= product.StockQuantity)
                    {
                        existingItem.Quantity += guestItem.Quantity;
                        amazon.Entry(existingItem).State = EntityState.Modified;
                    }
                }
                else
                {
                    // إضافة العنصر الجديد
                    userCart.CartItems.Add(new CartItem
                    {
                        ProductID = guestItem.ProductID,
                        Quantity = guestItem.Quantity,
                        Price = guestItem.Price,
                        ImgCover = guestItem.ImgCover,
                        CartID = userCart.CartID
                    });
                }
            }

            // حذف عربة الضيف
            amazon.Carts.Remove(guestCart);
            await amazon.SaveChangesAsync();
        }
    }
}