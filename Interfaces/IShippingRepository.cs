using project.DTO;
using project.DTOS.ShippingDTO;
using project.Models;

namespace project.Interfaces;

public interface IShippingRepository
{
    Task<IEnumerable<ShipperDTO>> GetAllShippingsAsync();
    Task<ShippingDTO> GetShippingByIdAsync(int id);
    Task<ShippingDTO> CreateShippingAsync(CreateShippingDTO shippingDto);
    Task<bool> DeleteShippingAsync(int id);
    Task<bool> UpdateShippingAsync(int id, UpdateShippingDTO shippingDto);
    Task<ShippingDTO> GetShippingByOrderIdAsync(int orderId);
    Task<ShippingDTO> CreateOrUpdateShippingAsync(CreateShippingDTO shippingDto);
    Task<ShippingDetailsDto> GetShippingDetailsAsync(int shippingId, string currentUserId);
    Task<IEnumerable<ShipperDTO>> GetShippingsByShipperId(string id);
    Task<IEnumerable<object>> GetUserShippingAddressesAsync(string userId);





}
