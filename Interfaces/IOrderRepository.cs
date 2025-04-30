using System.Linq.Expressions;
using project.DTOS.ShippingDTO;
using project.Models;

namespace project.Interfaces
{
    public interface IOrderRepository : IGenericRepository<Order>
    {


        public interface IOrderRepository : IGenericRepository<Order>
        {
            Task<Order> GetOrderByIdAsync(int orderId);

            Task<List<Order>> GetOrdersByCustomerIdAsync(string customerId);

            Task CreateOrderAsync(Order order);

            Task UpdateOrderStatusAsync(int orderId, string status);

            Task DeleteOrderAsync(int orderId);

            Task<Order> CreateOrderFromCartAsync(string customerId);
            //Task<List<ShipperDTO>> GetShipperById(string id);

        }

    }
}
