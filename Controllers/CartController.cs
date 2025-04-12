using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using project.DTO.CartDTOs;
using project.Repository;
using project.UnitOfWorks;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly UnitOfWork _unit;
        private readonly IMapper _mapper;
        private readonly CartRepository _repository;

        public CartController(UnitOfWork unit, IMapper mapper, CartRepository repository)
        {
            _unit = unit;
            _mapper = mapper;
            _repository = repository;
        }

        [HttpGet("{applicationUserId}")]
        public async Task<IActionResult> GetCart(string applicationUserId)
        {
            var cart = await _repository.GetCartByUserIdAsync(applicationUserId);
            if (cart == null) return NotFound();

            var cartDto = _mapper.Map<CartDto>(cart);
            cartDto.Items ??= new List<CartItemDto>();

            return Ok(cartDto);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddToCart(string applicationUserId, int productId)
        {
            try
            {
                await _repository.AddToCartAsync(applicationUserId, productId);
                return Ok(new { message = "Product added to cart" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("remove")]
        public async Task<IActionResult> RemoveFromCart(string applicationUserId, int productId)
        {
            await _repository.RemoveFromCartAsync(applicationUserId, productId);
            return Ok(new { message = "Product removed from cart" });
        }


        [HttpPost("increase")]
        public async Task<IActionResult> IncreaseQuantity(string applicationUserId, int productId)
        {
            try
            {
                await _repository.IncreaseQuantityAsync(applicationUserId, productId);
                return Ok(new { message = "Quantity increased successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("decrease")]
        public async Task<IActionResult> DecreaseQuantity(string applicationUserId, int productId)
        {
            try
            {
                await _repository.DecreaseQuantityAsync(applicationUserId, productId);
                return Ok(new { message = "Quantity decreased successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

    }
}
