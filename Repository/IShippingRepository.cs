using project.DTO;
using project.DTOs;
using project.Models;

namespace project.Repositories;

public interface IShippingRepository
{
    Task<IEnumerable<ShippingDTO>> GetAllShippingsAsync();
    Task<ShippingDTO> GetShippingByIdAsync(int id);
    Task<ShippingDTO> CreateShippingAsync(CreateShippingDTO shippingDto);
    Task<bool> DeleteShippingAsync(int id);
    Task<bool> UpdateShippingAsync(int id, UpdateShippingDTO shippingDto);

}
