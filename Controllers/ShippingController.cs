using Microsoft.AspNetCore.Mvc;
using project.DTOS.ShippingDTO;
using project.Interfaces;

namespace project.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ShippingController : ControllerBase
{
    private readonly IShippingRepository _shippingRepository;

    public ShippingController(IShippingRepository shippingRepository)
    {
        _shippingRepository = shippingRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllShippings()
    {
        var shippings = await _shippingRepository.GetAllShippingsAsync();
        return Ok(shippings);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetShippingById(int id)
    {
        var shipping = await _shippingRepository.GetShippingByIdAsync(id);
        if (shipping == null) return NotFound("Shipping not found.");
        return Ok(shipping);
    }

    [HttpPost]
    public async Task<IActionResult> CreateShipping([FromBody] CreateShippingDTO shippingDto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var newShipping = await _shippingRepository.CreateShippingAsync(shippingDto);
        return CreatedAtAction(nameof(GetShippingById), new { id = newShipping.ShippingID }, newShipping);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateShipping(int id, [FromBody] UpdateShippingDTO shippingDto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var isUpdated = await _shippingRepository.UpdateShippingAsync(id, shippingDto);
        if (!isUpdated) return NotFound("Shipping not found.");
        return NoContent();
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteShipping(int id)
    {
        var isDeleted = await _shippingRepository.DeleteShippingAsync(id);
        if (!isDeleted) return NotFound("Shipping not found.");
        return NoContent();
    }
}
