using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project.DTO.OrderDTO;
using project.DTOS.ShippingDTO;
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
        private readonly AmazonCloneDBContext _amazon;

        public OrderController(UnitOfWork unit, IMapper mapper, OrderRepository repository , AmazonCloneDBContext amazon)
        {
            _unit = unit;
            _mapper = mapper;
            _repository = repository;
            _amazon = amazon;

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
        public async Task<IActionResult> GetOrdersByCustomer(string customerId)
        {
            var orders = await _repository.GetOrdersByCustomerIdAsync(customerId);
            var orderDtos = _mapper.Map<List<OrderDto>>(orders);
            return Ok(orderDtos);
        }

        //[HttpPost]
        //public async Task<IActionResult> CreateOrder([FromBody] OrderDto orderDto)
        //{
        //    try
        //    {
        //        var order = _mapper.Map<Order>(orderDto);
        //        await _repository.CreateOrderAsync(order);
        //        return Ok(new { message = "Order created successfully" });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { message = "An error occurred while creating the order.", error = ex.Message });
        //    }
        //}

        [HttpPut("{orderId}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, [FromBody] string status)
        {
            await _repository.UpdateOrderStatusAsync(orderId, status);
            return Ok(new { message = "Order status updated successfully" });
        }

        [HttpDelete("{orderId}")]
        public async Task<IActionResult> DeleteOrder(int orderId)
        {
            try
            {
                await _repository.DeleteOrderAsync(orderId);
                return Ok(new { message = "Order deleted successfully" });
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the order." });
            }
        }

        [HttpPost("place-order/{customerId}")]
        public async Task<IActionResult> PlaceOrderFromCart(string customerId)
        {
            try
            {
                // استقبل السعر من الهيدر
                var finalTotalHeader = Request.Headers["Final-Total"];
                if (!decimal.TryParse(finalTotalHeader, out decimal finalTotal))
                {
                    return BadRequest(new { message = "Invalid or missing Final-Total header." });
                }

                await _repository.CreateOrderFromCartAsync(customerId, finalTotal);

                return Ok(new { message = "Order placed successfully" });
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while placing the order.", error = ex.Message });
            }
        }


        [HttpGet("current/{customerId}")]
        public async Task<IActionResult> GetCurrentOrder(string customerId)
        {
            var order = await _repository.GetCurrentOrderAsync(customerId);
            if (order == null)
                return NotFound(new { message = "No current order found." });

            var orderDto = _mapper.Map<OrderDto>(order);
            return Ok(orderDto);
    
        
        
        }



        [HttpGet("all")]
        public async Task<IActionResult> GetAllOrders([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            if (page < 1 || pageSize < 1)
                return BadRequest(new { message = "Page and pageSize must be greater than 0." });

            var orders = await _repository.GetAllOrdersPagedAsync(page, pageSize);
            var totalOrders = await _repository.GetTotalOrdersCountAsync();

            var orderDtos = _mapper.Map<List<OrderDto>>(orders);

            return Ok(new
            {
                totalCount = totalOrders,
                page,
                pageSize,
                data = orderDtos
            });
        }


        [HttpGet("GetShipperById/{id}")]
        public async Task<IActionResult> GetShipperById(string id)
        {
            var shipper = await _repository.GetShipperById(id);
            if (shipper == null)
                return NotFound(new { message = "Shipper not found." });
            var shipperDto = _mapper.Map<List<ShipperDTO>>(shipper);
            return Ok(shipperDto);
        }









        [HttpGet("CheckPaymentsForOrder/{orderId}")]
        public async Task<bool> CheckPaymentForOrder(int orderId)
        {
            var order = await _amazon.Orders
                .Include(p => p.Payments)
                .FirstOrDefaultAsync(o => o.OrderID == orderId);
            if (order.Payments.Count == 0) return false;
            return true;
        }
    }





}