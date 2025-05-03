using Microsoft.EntityFrameworkCore;
using project.DTOS.ShippingDTO;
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
                .Where(o => o.ApplicationUserId == customerId &&
                            amazon.DeliveryOrderTrack
                                .Where(dot => dot.OrderID == o.OrderID)
                                .All(dot => dot.RequestType == 0))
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
                UpdateAsync(order); // Assuming this updates the tracking state
                await amazon.SaveChangesAsync();

              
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

        //public async Task CreateOrderFromCartAsync(string customerId)
        //{
        //    // Get the customer's cart
        //    var cart = await amazon.Carts
        //        .Include(c => c.CartItems)
        //        .ThenInclude(ci => ci.Product)
        //        .FirstOrDefaultAsync(c => c.ApplicationUserId == customerId);

        //    if (cart == null)
        //    {
        //        throw new ArgumentException("Cart not found for the customer.", nameof(customerId));
        //    }

        //    foreach (var item in cart.CartItems)
        //    {
        //        var product = item.Product;
        //        product.StockQuantity -= item.Quantity ?? 0;
        //    }

        //    // Create a new order
        //    var order = new Order
        //    {
        //        ApplicationUserId = customerId,
        //        OrderDate = DateTime.UtcNow,
        //        OrderStatus = "Pending", // Default status
        //        TotalAmount = cart.CartItems.Sum(ci => (ci.Quantity ?? 0) * (ci.Price ?? 0)),
        //        OrderItems = cart.CartItems.Select(ci => new OrderItem
        //        {
        //            ProductID = ci.ProductID,
        //            Quantity = ci.Quantity,
        //            SubTotal = (ci.Quantity ?? 0) * (ci.Price ?? 0),
        //        }).ToList()
        //    };

        //    // Add the order to the database
        //    await amazon.Orders.AddAsync(order);

        //    // Save to generate OrderID
        //    await amazon.SaveChangesAsync();

        //    // Create related shipping record with the new OrderID
        //    var shipping = new Shipping
        //    {
        //        OrderID = order.OrderID,
        //        // باقي الحقول تفضل فاضية
        //    };

        //    //var payment = new Payment
        //    //{
        //    //    OrderID = order.OrderID,

        //    //    PaymentMethod = "CashOnDelivery",

        //    //    ApplicationUserId = customerId,
        //    //    // باقي الحقول تفضل فاضية
        //    ////};


        //    //await amazon.Payments.AddAsync(payment);

        //    //await amazon.Shippings.AddAsync(shipping);



        //    // Clear the cart
        //    amazon.CartItems.RemoveRange(cart.CartItems);

        //    // Save all changes
        //    await amazon.SaveChangesAsync();
        //}



        public async Task<Order> GetCurrentOrderAsync(string customerId)
        {
            return await amazon.Orders
                .Where(o => o.ApplicationUserId == customerId && o.OrderStatus == "Pending")
                .OrderByDescending(o => o.OrderDate)
                .FirstOrDefaultAsync();
        }
        public async Task<List<Order>> GetAllOrdersPagedAsync(int page, int pageSize)
        {
            return await amazon.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.OrderDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetTotalOrdersCountAsync()
        {
            return await amazon.Orders.CountAsync();
        }

        //public async Task<List<ShipperDTO>> GetShipperById(string id)
        //{
        //    var orders = await amazon.Orders
        //        .Where(o => o.ApplicationUserId == id)
        //        .Include(o => o.Shippings)
        //        .Include(o => o.ApplicationUser)
        //        .ToListAsync();

        //    if (orders == null || orders.Count == 0)
        //        return new List<ShipperDTO>();

        //    var shipperList = new List<ShipperDTO>();

        //    foreach (var order in orders)
        //    {
        //        foreach (var shipping in order.Shippings)
        //        {
        //            shipperList.Add(new ShipperDTO
        //            {
        //                UserName = order.ApplicationUser.UserName,
        //                OrderStatus = order.OrderStatus,
        //                ShippingStatus = shipping.ShippingStatus,
        //                ShippingAddress = shipping.ShippingAddress
        //            });
        //        }
        //    }

        //    return shipperList;
        //}

        public async Task<List<ShipperDTO>> GetAllShippings()
        {
            var orders = await amazon.Orders
               
                .Include(o => o.Shippings)
                .Include(o => o.ApplicationUser)
                .ToListAsync();

            if (orders == null || orders.Count == 0)
                return new List<ShipperDTO>();

            var shipperList = new List<ShipperDTO>();

            foreach (var order in orders)
            {
                foreach (var shipping in order.Shippings)
                {
                    shipperList.Add(new ShipperDTO
                    {
                        UserName = order.ApplicationUser.UserName,
                        OrderStatus = order.OrderStatus,
                        ShippingStatus = shipping.ShippingStatus,
                        ShippingAddress = shipping.ShippingAddress
                    });
                }
            }

            return shipperList;
        }



        public async Task<List<ShipperDTO>> GetShipperById(string id)
        {
            var orders = await amazon.Orders
                .Where(o => o.ApplicationUserId == id)
                .Include(o => o.Shippings)
                .Include(o => o.ApplicationUser)
                .ToListAsync();

            if (orders == null || orders.Count == 0)
                return new List<ShipperDTO>();

            var shipperList = new List<ShipperDTO>();

            foreach (var order in orders)
            {
                foreach (var shipping in order.Shippings)
                {
                    shipperList.Add(new ShipperDTO
                    {
                        UserName = order.ApplicationUser.UserName,
                        OrderStatus = order.OrderStatus,
                        ShippingStatus = shipping.ShippingStatus,
                        ShippingAddress = shipping.ShippingAddress,
                        ShippingDate = shipping.ShippingDate,
                    });
                }
            }

            return shipperList;
        }

        public async Task CreateOrderFromCartAsync(string customerId, decimal finalTotal)
        {
            var cart = await amazon.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.ApplicationUserId == customerId);

            if (cart == null)
            {
                throw new ArgumentException("Cart not found for the customer.", nameof(customerId));
            }

            foreach (var item in cart.CartItems)
            {
                var product = item.Product;
                product.StockQuantity -= item.Quantity ?? 0;
            }

            var order = new Order
            {
                ApplicationUserId = customerId,
                OrderDate = DateTime.UtcNow,
                OrderStatus = "Pending",
                TotalAmount = finalTotal, // ✅ السعر اللي جالك من الهيدر
                OrderItems = cart.CartItems.Select(ci => new OrderItem
                {
                    ProductID = ci.ProductID,
                    Quantity = ci.Quantity,
                    SubTotal = (ci.Quantity ?? 0) * (ci.Price ?? 0),
                }).ToList()
            };

            await amazon.Orders.AddAsync(order);
            await amazon.SaveChangesAsync();

            var shipping = new Shipping
            {
                OrderID = order.OrderID,
            };

            amazon.CartItems.RemoveRange(cart.CartItems);
            await amazon.SaveChangesAsync();
        }



    }
}