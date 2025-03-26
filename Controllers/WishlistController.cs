using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using project.DTO.WishListDTO;
using project.Repository;
using project.UnitOfWorks;
using System.Threading.Tasks;

namespace project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WishlistController : ControllerBase
    {
        private readonly UnitOfWork _unit;
        private readonly IMapper _mapper;
        private readonly WishlistRepository _repository;

        public WishlistController(UnitOfWork unit, IMapper mapper, WishlistRepository repository)
        {
            _unit = unit;
            _mapper = mapper;
            _repository = repository;
        }

        [HttpGet("{customerId}")]
        public async Task<IActionResult> GetWishlist(string customerId)
        {
            var wishlist = await _repository.GetWishlistByCustomerIdAsync(customerId);
            if (wishlist == null) return NotFound();

            var wishlistDto = _mapper.Map<WishlistDto>(wishlist);
            return Ok(wishlistDto);
        }
        [HttpPost("add")]
        public async Task<IActionResult> AddToWishlist(string customerId, int productId)
        {
            try
            {
                await _repository.AddToWishlistAsync(customerId, productId);
                return Ok(new { message = "Product added to wishlist" });
            }
            catch (Exception ex)
            {
                // Log the error
                Console.WriteLine("Error in AddToWishlist:");
                Console.WriteLine(ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("remove")]
        public async Task<IActionResult> RemoveFromWishlist(string customerId, int productId)
        {
            try
            {
                await _repository.RemoveFromWishlistAsync(customerId, productId);
                return Ok(new { message = "Product removed from wishlist" });
            }
            catch (Exception ex)
            {
                // Log the error
                Console.WriteLine("Error in RemoveFromWishlist:");
                Console.WriteLine(ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
    
       
   