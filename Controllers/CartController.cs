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

        [HttpGet("{customerId}")]
        public async Task<IActionResult> GetCart(int customerId)
        {
            var cart = await _repository.GetCartByCustomerIdAsync(customerId);
            if (cart == null) return NotFound();

            var cartDto = _mapper.Map<CartDto>(cart);
            cartDto.Items ??= new List<CartItemDto>();

            return Ok(cartDto);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddToCart(int customerId, int productId)
        {
            try
            {
                await _repository.AddToCartAsync(customerId, productId);
                return Ok(new { message = "Product added to cart" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("remove")]
        public async Task<IActionResult> RemoveFromCart(int customerId, int productId)
        {
            await _repository.RemoveFromCartAsync(customerId, productId);
            return Ok(new { message = "Product removed from cart" });
        }
    }
}
