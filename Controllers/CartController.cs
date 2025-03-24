//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using project.Models;
//using System.Linq;
//using System.Threading.Tasks;

//[Route("api/[controller]")]
//[ApiController]
//public class CartController : ControllerBase
//{
//    private readonly AmazonCloneDBContext _context;

//    public CartController(AmazonCloneDBContext context)
//    {
//        _context = context;
//    }

//    // 1. جلب عربة المستخدم
//    [HttpGet("{customerId}")]
//    public async Task<IActionResult> GetCart(int customerId)
//    {
//        var cart = await _context.Carts
//            .Include(c => c.CartItems)
//            .ThenInclude(ci => ci.Product)
//            .FirstOrDefaultAsync(c => c.ApplicationUserId == customerId);

//        if (cart == null || !cart.CartItems.Any())
//        {
//            return Ok(new { message = "السلة فارغة" });
//        }

//        return Ok(cart);
//    }

//    // 2. إضافة منتج إلى العربة
//    [HttpPost("add")]
//    public async Task<IActionResult> AddToCart(int customerId, int productId, int quantity)
//    {
//        var cart = await _context.Carts
//            .Include(c => c.CartItems)
//            .FirstOrDefaultAsync(c => c.CustomerId == customerId);

//        if (cart == null)
//        {
//            cart = new Cart { CustomerId = customerId };
//            _context.Carts.Add(cart);
//            await _context.SaveChangesAsync();
//        }

//        var cartItem = cart.CartItems.FirstOrDefault(ci => ci.ProductID == productId);

//        if (cartItem != null)
//        {
//            cartItem.Quantity += quantity;
//        }
//        else
//        {
//            var product = await _context.Products.FindAsync(productId);
//            if (product == null) return NotFound("المنتج غير موجود");

//            cartItem = new CartItem
//            {
//                CartID = cart.CartID,
//                ProductID = productId,
//                Quantity = quantity,
//                Price = product.Price,
//                ImgCover = product.ImgCover
//            };

//            cart.CartItems.Add(cartItem);
//        }

//        await _context.SaveChangesAsync();
//        return Ok(cart);
//    }

//    // 3. تحديث كمية المنتج في العربة
//    [HttpPut("update")]
//    public async Task<IActionResult> UpdateCartItem(int customerId, int productId, int quantity)
//    {
//        var cartItem = await _context.CartItems
//            .Include(ci => ci.Cart)
//            .FirstOrDefaultAsync(ci => ci.Cart.CustomerId == customerId && ci.ProductID == productId);

//        if (cartItem == null) return NotFound("العنصر غير موجود في العربة");

//        if (quantity > 0)
//        {
//            cartItem.Quantity = quantity;
//        }
//        else
//        {
//            _context.CartItems.Remove(cartItem);
//        }

//        await _context.SaveChangesAsync();
//        return Ok(cartItem);
//    }

//    // 4. حذف منتج من العربة
//    [HttpDelete("remove")]
//    public async Task<IActionResult> RemoveFromCart(int customerId, int productId)
//    {
//        var cartItem = await _context.CartItems
//            .Include(ci => ci.Cart)
//            .FirstOrDefaultAsync(ci => ci.Cart.CustomerId == customerId && ci.ProductID == productId);

//        if (cartItem == null) return NotFound("العنصر غير موجود في العربة");

//        _context.CartItems.Remove(cartItem);
//        await _context.SaveChangesAsync();

//        return Ok(new { message = "تم حذف المنتج من العربة" });
//    }

//    // 5. إفراغ العربة بالكامل
//    [HttpDelete("clear")]
//    public async Task<IActionResult> ClearCart(int customerId)
//    {
//        var cart = await _context.Carts
//            .Include(c => c.CartItems)
//            .FirstOrDefaultAsync(c => c.CustomerId == customerId);

//        if (cart == null || !cart.CartItems.Any())
//        {
//            return Ok(new { message = "السلة فارغة بالفعل" });
//        }

//        _context.CartItems.RemoveRange(cart.CartItems);
//        await _context.SaveChangesAsync();

//        return Ok(new { message = "تم إفراغ العربة بنجاح" });
//    }
//}
