using Microsoft.EntityFrameworkCore;
using project.DTO;
using project.DTOS.ShippingDTO;
using project.Interfaces;
using project.Models;

namespace project.Repositories;

public class ShippingRepository : IShippingRepository
{
    private readonly AmazonCloneDBContext _context;

    public ShippingRepository(AmazonCloneDBContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ShipperDTO>> GetAllShippingsAsync()
    {
        return await _context.Shippings
            .Select(s => new ShipperDTO
            {
                ShippingID = s.ShippingID,
                ShippingAddress = s.ShippingAddress,
                ShippingDate = s.ShippingDate,
                TrackingNumber = s.TrackingNumber,
                ShippingStatus = s.ShippingStatus,
                OrderID = s.OrderID,
                UserName = s.Order.ApplicationUser.UserName,
                OrderStatus = s.Order.OrderStatus
            }).ToListAsync();
    }
    //public async Task<IEnumerable<ShipperDTO>> GetShippingsByShipperId(string userId)
    //{
    //    return await _context.Shippings
    //        .Where(s => s.Id == userId)
    //        .Select(s => new ShipperDTO
    //        {
    //            ShippingID = s.ShippingID,
    //            ShippingAddress = s.ShippingAddress,
    //            ShippingDate = s.ShippingDate,
    //            TrackingNumber = s.TrackingNumber,
    //            ShippingStatus = s.ShippingStatus,
    //            OrderID = s.OrderID,
    //          UserName=  s.Order.ApplicationUser.UserName,
    //          OrderStatus = s.Order.OrderStatus
    //        }).ToListAsync();
    //}

    public async Task<ShippingDTO> CreateOrUpdateShippingAsync(CreateShippingDTO shippingDto)
    {
        try
        {
            var existingShipping = await _context.Shippings
                .FirstOrDefaultAsync(s => s.OrderID == shippingDto.OrderID);

            if (existingShipping != null)
            {
                // Update existing  
                existingShipping.ShippingAddress = shippingDto.ShippingAddress;
                existingShipping.ShippingDate = shippingDto.ShippingDate; // No parsing needed for DateTime?  
                existingShipping.TrackingNumber = shippingDto.TrackingNumber;
                existingShipping.ShippingStatus = shippingDto.ShippingStatus;

                await _context.SaveChangesAsync();

                return MapToDto(existingShipping);
            }

            // Fix for CS0019: Operator '??' cannot be applied to operands of type 'int?' and 'string'  
            // The issue occurs because `TrackingNumber` is of type `int?`, and `Guid.NewGuid().ToString()` is a string.  
            // To fix this, we need to ensure that the fallback value is of the same type as `TrackingNumber`.  

            var newShipping = new Shipping
            {
                ShippingAddress = shippingDto.ShippingAddress,
                ShippingDate = shippingDto.ShippingDate,
                TrackingNumber = shippingDto.TrackingNumber ?? 0, // Use a default integer value (e.g., 0) for `TrackingNumber`  
                ShippingStatus = shippingDto.ShippingStatus,
                OrderID = shippingDto.OrderID,
                
            };

            _context.Shippings.Add(newShipping);
            await _context.SaveChangesAsync();

            return MapToDto(newShipping);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Repository error: {ex}");
            throw;
        }
    }

    private ShippingDTO MapToDto(Shipping shipping)
    {
        return new ShippingDTO
        {
            ShippingID = shipping.ShippingID,
            ShippingAddress = shipping.ShippingAddress,
            ShippingDate = shipping.ShippingDate,
            TrackingNumber = shipping.TrackingNumber,
            ShippingStatus = shipping.ShippingStatus,
            OrderID = shipping.OrderID
        };
    }
    public async Task<ShippingDTO> GetShippingByOrderIdAsync(int orderId)
    {
        var shipping = await _context.Shippings
            .FirstOrDefaultAsync(s => s.OrderID == orderId);

        if (shipping == null) return null;

        return new ShippingDTO
        {
            ShippingID = shipping.ShippingID,
            ShippingAddress = shipping.ShippingAddress,
            ShippingDate = shipping.ShippingDate,
            TrackingNumber = shipping.TrackingNumber,
            ShippingStatus = shipping.ShippingStatus,
            OrderID = shipping.OrderID
        };
    }

    public async Task<ShippingDTO> GetShippingByIdAsync(int id)
    {
        var shipping = await _context.Shippings.FindAsync(id);
        if (shipping == null) return null;

        return new ShippingDTO
        {
            ShippingID = shipping.ShippingID,
            ShippingAddress = shipping.ShippingAddress,
            ShippingDate = shipping.ShippingDate,
            TrackingNumber = shipping.TrackingNumber,
            ShippingStatus = shipping.ShippingStatus,
            OrderID = shipping.OrderID
        };
    }

    public async Task<ShippingDTO> CreateShippingAsync(CreateShippingDTO shippingDto)
    {
        var shipping = new Shipping
        {
            ShippingAddress = shippingDto.ShippingAddress,
            ShippingDate = shippingDto.ShippingDate,
            TrackingNumber = shippingDto.TrackingNumber,
            ShippingStatus = shippingDto.ShippingStatus,
            OrderID = shippingDto.OrderID
        };

        _context.Shippings.Add(shipping);
        await _context.SaveChangesAsync();

        return new ShippingDTO
        {
            ShippingID = shipping.ShippingID,
            ShippingAddress = shipping.ShippingAddress,
            ShippingDate = shipping.ShippingDate,
            TrackingNumber = shipping.TrackingNumber,
            ShippingStatus = shipping.ShippingStatus,
            OrderID = shipping.OrderID
        };
    }

    public async Task<bool> UpdateShippingAsync(int id, UpdateShippingDTO shippingDto)
    {
        var shipping = await _context.Shippings.FindAsync(id);
        if (shipping == null) return false;

        shipping.ShippingAddress = shippingDto.ShippingAddress;
        shipping.ShippingDate = shippingDto.ShippingDate;
        shipping.TrackingNumber = shippingDto.TrackingNumber;
        shipping.ShippingStatus = shippingDto.ShippingStatus;
        shipping.OrderID = shippingDto.OrderID;


        await _context.SaveChangesAsync();
        return true;
    }


    public async Task<bool> DeleteShippingAsync(int id)
    {
        var shipping = await _context.Shippings.FindAsync(id);
        if (shipping == null) return false;

        _context.Shippings.Remove(shipping);
        await _context.SaveChangesAsync();
        return true;
    }
    public async Task<ShippingDetailsDto?> GetShippingDetailsAsync(int shippingId, string currentUserId)
    {
        return await _context.Shippings
            .Where(s => s.ShippingID == shippingId && s.Order.ApplicationUserId == currentUserId)
            .Include(s => s.Order)
                .ThenInclude(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
            .Include(s => s.Order)
                .ThenInclude(o => o.Payments)
            .Select(s => new ShippingDetailsDto
            {
                ShippingId = s.ShippingID,
                ShippingAddress = s.ShippingAddress,
                ShippingDate = s.ShippingDate,
                TrackingNumber = s.TrackingNumber,
                ShippingStatus = s.ShippingStatus,

                OrderId = s.Order.OrderID,
                OrderDate = s.Order.OrderDate,
                OrderStatus = s.Order.OrderStatus,
                TotalAmount = s.Order.TotalAmount,

                PaymentMethod = s.Order.Payments.FirstOrDefault()!.PaymentMethod,
                PaymentStatus = s.Order.Payments.FirstOrDefault()!.PaymentStatus,
                PaymentDate = s.Order.Payments.FirstOrDefault()!.PaymentDate,

                Products = s.Order.OrderItems.Select(oi => new ShippingProductItemDto
                {
                    ProductId = oi.Product.ProductID,
                    ProductName = oi.Product.Name,
                    ProductImageUrl = oi.Product.ImgCover,
                    Quantity = oi.Quantity ?? 0,
                    Price = (decimal)oi.Product.Price!,
                    SubTotal = oi.SubTotal ?? 0
                }).ToList(),

                ApplicationUserId = s.Order.ApplicationUserId
            })
            .AsNoTracking()
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<ShipperDTO>> GetShippingsByShipperId(string userId)
    {
        return await _context.Shippings
            .Where(s => s.Order.ApplicationUserId == userId)
            .Select(s => new ShipperDTO
            {
                ShippingID = s.ShippingID,
                ShippingAddress = s.ShippingAddress,
                ShippingDate = s.ShippingDate,
                TrackingNumber = s.TrackingNumber,
                ShippingStatus = s.ShippingStatus,
                OrderID = s.OrderID,
                UserName = s.Order.ApplicationUser.UserName,
                OrderStatus = s.Order.OrderStatus
            }).ToListAsync();
    }






    public async Task<IEnumerable<object>> GetUserShippingAddressesAsync(string userId)
    {
        var addresses = await _context.Shippings
            .Where(s => s.Order.ApplicationUserId == userId)
            .Select(s => new
            {
                s.ShippingAddress,

            })
            .ToListAsync();

        return addresses;
    }
}
