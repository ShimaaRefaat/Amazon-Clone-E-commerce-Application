using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using project.DTO.OrderDTO;
using project.Models;
using project.Repository;
using project.UnitOfWorks;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly UnitOfWork _unit;
        private readonly IMapper _mapper;
        private readonly OrderRepository _repository;

        public OrderController(UnitOfWork unit, IMapper mapper, OrderRepository repository)
        {
            _unit = unit;
            _mapper = mapper;
            _repository = repository;
        }

        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetOrder(int orderId)
        {
            var order = await _repository.GetOrderByIdAsync(orderId);
            if (order == null) return NotFound();

            var orderDto = _mapper.Map<OrderDto>(order);
            return Ok(orderDto);
        }

        [HttpGet("customer/{customerId}")]
        public async Task<IActionResult> GetOrdersByCustomer(int customerId)
        {
            var orders = await _repository.GetOrdersByCustomerIdAsync(customerId);
            var orderDtos = _mapper.Map<List<OrderDto>>(orders);
            return Ok(orderDtos);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] OrderDto orderDto)
        {
            try
            {
                // Log the incoming DTO
                Console.WriteLine("Incoming OrderDto:");
                Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(orderDto));

                // Map OrderDto to Order
                var order = _mapper.Map<Order>(orderDto);

                // Log the mapped Order entity
                Console.WriteLine("Mapped Order:");
                Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(order));

                // Add the order to the database
                await _repository.CreateOrderAsync(order);

                return Ok(new { message = "Order created successfully" });
            }
            catch (Exception ex)
            {
                // Log the inner exception
                var innerException = ex.InnerException?.Message ?? ex.Message;
                Console.WriteLine("Error occurred:");
                Console.WriteLine(innerException);
                return StatusCode(500, new { message = "An error occurred while creating the order.", error = innerException });
            }
        }

        [HttpPut("{orderId}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, [FromBody] string status)
        {
            await _repository.UpdateOrderStatusAsync(orderId, status);
            return Ok(new { message = "Order status updated successfully" });
        }

        [HttpDelete("{orderId}")]
        public async Task<IActionResult> DeleteOrder(int orderId)
        {
            await _repository.DeleteOrderAsync(orderId);
            return Ok(new { message = "Order deleted successfully" });
        }
    }
}