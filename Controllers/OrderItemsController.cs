using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project.Models;
using project.DTOS.OrderItemsDto;

namespace project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderItemsController : ControllerBase
    {
        private readonly AmazonCloneDBContext _context;

        public OrderItemsController(AmazonCloneDBContext context)
        {
            _context = context;
        }

        // ✅ Get All Order Items
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderItemDto>>> GetOrderItems()
        {
            return await _context.OrderItems
                .Include(o => o.Product)
                .Select(o => new OrderItemDto
                {
                    OrderitemId = o.OrderitemId,
                    Quantity = o.Quantity,
                    SubTotal = o.SubTotal,
                    ProductID = o.ProductID,
                    ProductName = o.Product.Name,
                    ProductImageUrl = o.Product.ProductImages.FirstOrDefault().ImageURL
                }).ToListAsync();
        }

        // ✅ Get Order Items By Order ID
        [HttpGet("ByOrder/{orderId}")]
        public async Task<ActionResult<IEnumerable<OrderItemDto>>> GetItemsByOrderId(int orderId)
        {
            var items = await _context.OrderItems
                .Include(o => o.Product)
                .Where(o => o.OrderID == orderId)
                .Select(o => new OrderItemDto
                {
                    OrderitemId = o.OrderitemId,
                    Quantity = o.Quantity,
                    SubTotal = o.SubTotal,
                    ProductID = o.ProductID,
                    ProductName = o.Product.Name,
                    ProductImageUrl = o.Product.ProductImages.FirstOrDefault().ImageURL
                }).ToListAsync();

            if (items == null || OrderItemExists(5))
                return NotFound($"No items found for Order ID {orderId}");

            return items;
        }

        // ✅ Get Single OrderItem By ID
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderItemDto>> GetOrderItem(int id)
        {
            var orderItem = await _context.OrderItems
                .Include(o => o.Product)
                .Where(o => o.OrderitemId == id)
                .Select(o => new OrderItemDto
                {
                    OrderitemId = o.OrderitemId,
                    Quantity = o.Quantity,
                    SubTotal = o.SubTotal,
                    ProductID = o.ProductID,
                    ProductName = o.Product.Name,
                    ProductImageUrl = o.Product.ProductImages.FirstOrDefault().ImageURL
                }).FirstOrDefaultAsync();

            if (orderItem == null)
                return NotFound();

            return orderItem;
        }

        // ✅ Create new Order Item
        [HttpPost]
        public async Task<ActionResult<OrderItem>> PostOrderItem(OrderItem orderItem)
        {
            _context.OrderItems.Add(orderItem);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetOrderItem", new { id = orderItem.OrderitemId }, orderItem);
        }

        // ✅ Update an Order Item
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOrderItem(int id, OrderItem orderItem)
        {
            if (id != orderItem.OrderitemId)
                return BadRequest();

            _context.Entry(orderItem).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OrderItemExists(id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // ✅ Delete Order Item
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrderItem(int id)
        {
            var orderItem = await _context.OrderItems.FindAsync(id);
            if (orderItem == null)
                return NotFound();

            _context.OrderItems.Remove(orderItem);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool OrderItemExists(int id)
        {
            return _context.OrderItems.Any(e => e.OrderitemId == id);
        }
    }
}
