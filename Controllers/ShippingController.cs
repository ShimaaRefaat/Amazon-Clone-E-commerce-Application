using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol.Core.Types;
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

    [HttpGet("GetShipperById/{id}")]
    public async Task<IActionResult> GetShipperById(string id)
    {
        var shipper = await _shippingRepository.GetShippingsByShipperId(id);
        if (shipper == null)
            return NotFound(new { message = "Shipper not found." });
       
        return Ok(shipper);
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrUpdateShipping([FromBody] CreateShippingDTO shippingDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var shipping = await _shippingRepository.CreateOrUpdateShippingAsync(shippingDto);

        return Ok(shipping);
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


    [HttpGet("order/{orderId}")]
    public async Task<IActionResult> GetShippingByOrderId(int orderId)
    {
        var shipping = await _shippingRepository.GetShippingByOrderIdAsync(orderId);

        if (shipping == null)
            return NotFound("Shipping not found for this order.");

        return Ok(shipping);
    }


    [HttpGet("details/{shippingId}")]

    public async Task<IActionResult> GetShippingDetails(int shippingId, string currentuserid)
    {
        var shippingDetails = await _shippingRepository.GetShippingDetailsAsync(shippingId, currentuserid);
        if (shippingDetails == null)
            return NotFound("Shipping details not found.");

        return Ok(shippingDetails);
    }

    [HttpGet("user-shippings/{userId}")]
    public async Task<IActionResult> GetUserShippingAddresses(string userId)
    {
        var addresses = await _shippingRepository.GetUserShippingAddressesAsync(userId);
        if (addresses == null || !addresses.Any())
            return NotFound("No shipping addresses found for this user.");

        return Ok(addresses);
    }

}
