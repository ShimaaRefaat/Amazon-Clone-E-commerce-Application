using Microsoft.EntityFrameworkCore;
using project.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace project.Repository
{
    public class OrderRepository : GenericRepository<Order>
    {
        public OrderRepository(AmazonCloneDBContext _amazon) : base(_amazon) { }

        public async Task<Order> GetOrderByIdAsync(int orderId)
        {
            return await amazon.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.OrderID == orderId);
        }

        public async Task<List<Order>> GetOrdersByCustomerIdAsync(int customerId)
        {
            return await amazon.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Where(o => o.CustomerID == customerId)
                .ToListAsync();
        }

        public async Task CreateOrderAsync(Order order)
        {
            // Ensure OrderID and OrderItemID are not set manually
            order.OrderID = 0; // Reset OrderID (if it was set)
            foreach (var item in order.OrderItems)
            {
                item.OrderitemId = 0; // Reset OrderItemID (if it was set)
            }

            // Add the order to the database
            Add(order);
            await amazon.SaveChangesAsync();
        }

        public async Task UpdateOrderStatusAsync(int orderId, string status)
        {
            var order = await amazon.Orders.FindAsync(orderId);
            if (order != null)
            {
                order.OrderStatus = status;
                Update(order);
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
                Delete(orderId); // Pass the orderId to the GenericRepository's Delete method
                await amazon.SaveChangesAsync();
            }
            else
            {
                throw new ArgumentException("Order not found.", nameof(orderId));
            }
        }
    }
}