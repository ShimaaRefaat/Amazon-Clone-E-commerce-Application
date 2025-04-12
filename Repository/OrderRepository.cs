using Microsoft.EntityFrameworkCore;
using project.Interfaces;
using project.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace project.Repository
{
    public class OrderRepository : GenericRepository<Order>, IOrderRepository
    {
        public OrderRepository(AmazonCloneDBContext _amazon) : base(_amazon) { }

        public async Task<Order> GetOrderByIdAsync(int orderId)
        {
            return await amazon.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.OrderID == orderId);
        }

        public async Task<List<Order>> GetOrdersByCustomerIdAsync(string customerId)
        {
            return await amazon.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Where(o => o.ApplicationUserId == customerId)
                .ToListAsync();
        }

        public async Task CreateOrderAsync(Order order)
        {
            AddAsync(order);
            await amazon.SaveChangesAsync();
        }

        public async Task UpdateOrderStatusAsync(int orderId, string status)
        {
            var order = await amazon.Orders.FindAsync(orderId);
            if (order != null)
            {
                order.OrderStatus = status;
                UpdateAsync(order);
                await amazon.SaveChangesAsync();
            }
        }

        public async Task DeleteOrderAsync(int orderId)
        {
            var order = await amazon.Orders
                .Include(o => o.OrderItems) // Include related OrderItems
                .Include(o => o.Payments)   // Include related Payments
                .Include(o => o.Shippings)  // Include related Shippings (if applicable)
                .Include(o => o.Transactions) // Include related Transactions (if applicable)
                .FirstOrDefaultAsync(o => o.OrderID == orderId);

            if (order != null)
            {
                // Delete related OrderItems
                amazon.OrderItems.RemoveRange(order.OrderItems);

                // Delete related Payments
                amazon.Payments.RemoveRange(order.Payments);

                // Delete related Shippings (if applicable)
                if (order.Shippings != null)
                {
                    amazon.Shippings.RemoveRange(order.Shippings);
                }

                // Delete related Transactions (if applicable)
                if (order.Transactions != null)
                {
                    amazon.Transactions.RemoveRange(order.Transactions);
                }

                // Delete the Order using the GenericRepository's Delete method
                DeleteAsync(orderId); // Pass the orderId to the GenericRepository's Delete method
                await amazon.SaveChangesAsync();
            }
            else
            {
                throw new ArgumentException("Order not found.", nameof(orderId));
            }
        }

        public async Task CreateOrderFromCartAsync(string customerId)
        {
            // Get the customer's cart
            var cart = await amazon.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.ApplicationUserId == customerId);

            if (cart == null)
            {
                throw new ArgumentException("Cart not found for the customer.", nameof(customerId));
            }

            // Create a new order
            var order = new Order
            {
                ApplicationUserId = customerId,
                OrderDate = DateTime.UtcNow,
                OrderStatus = "Pending", // Default status
                TotalAmount = cart.CartItems.Sum(ci => (ci.Quantity ?? 0) * (ci.Price ?? 0)), // Calculate total amount
                OrderItems = cart.CartItems.Select(ci => new OrderItem
                {
                    ProductID = ci.ProductID,
                    Quantity = ci.Quantity,
                    SubTotal = (ci.Quantity ?? 0) * (ci.Price ?? 0),
                    // Exclude ImgCover from the mapping
                }).ToList()
            };

            // Add the order to the database
            AddAsync(order);

            // Clear the cart
            amazon.CartItems.RemoveRange(cart.CartItems);

            // Save changes
            await amazon.SaveChangesAsync();
        }


        public async Task<Order> GetCurrentOrderAsync(string customerId)
        {
            return await amazon.Orders
                .Where(o => o.ApplicationUserId == customerId && o.OrderStatus == "Pending")
                .OrderByDescending(o => o.OrderDate)
                .FirstOrDefaultAsync();
        }

    }
}