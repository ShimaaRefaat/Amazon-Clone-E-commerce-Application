using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project.DTOS.DeliveryDTO;
using project.Models;

namespace project.Repository
{
  public class DeliveryRepository
  {
    private readonly AmazonCloneDBContext _amazon;
        private readonly IMapper _mapper;
    public DeliveryRepository(AmazonCloneDBContext amazon)
    {
      _amazon = amazon;
    }
   
    public async Task<DeliveryTrackDTO> AddDeliveryTrackAsync(DeliveryTrackDTO deliveryOrderTrackDto)
    {
     
      var entity = new DeliveryOrderTrack
      {
        OrderID = deliveryOrderTrackDto.OrderID,
        DeliveryId = deliveryOrderTrackDto.DeliveryId,
        ClientMessege = deliveryOrderTrackDto.ClientMessege

       
      };

      await _amazon.DeliveryOrderTrack.AddAsync(entity);
      await _amazon.SaveChangesAsync();

     
      return new DeliveryTrackDTO
      {
        //OrderTrackId = entity.OrderTrackId,
        OrderID = entity.OrderID,
        DeliveryId = entity.DeliveryId,
        ClientMessege = entity.ClientMessege
      };
    }


    public async Task<bool> UpdateDeliveryTrackAsync(UpdateDeliveryTrack deliveryOrderTrack)
    {
      var entity = await _amazon.DeliveryOrderTrack
          .FirstOrDefaultAsync(x => x.OrderTrackId == deliveryOrderTrack.OrderTrackId);

      if (entity == null)
        return false; 

    
      entity.DeliveryId = deliveryOrderTrack.DeliveryId;
      entity.ClientMessege = deliveryOrderTrack.ClientMessege;
      entity.OrderID = deliveryOrderTrack.OrderID;

      _amazon.DeliveryOrderTrack.Update(entity);
      return await _amazon.SaveChangesAsync() > 0;
    }
    public async Task<bool> DeleteDeliveryTrackAsync(int id)
    {
      var entity = await _amazon.DeliveryOrderTrack
          .FirstOrDefaultAsync(x => x.OrderTrackId == id);
      if (entity == null)
        return false;
      _amazon.DeliveryOrderTrack.Remove(entity);
      return await _amazon.SaveChangesAsync() > 0;
    }





        public async Task<bool> CompleteDeliveryAsync(int orderTrackId)
        {
            // Fetch the specified delivery track  
            var deliveryTrack = await _amazon.DeliveryOrderTrack
                .Include(dt => dt.Order) // Ensure the order is included  
                    .ThenInclude(o => o.Shippings)
                .Include(dt => dt.Order)
                    .ThenInclude(o => o.Payments)
                .FirstOrDefaultAsync(x => x.OrderTrackId == orderTrackId);

            if (deliveryTrack == null || deliveryTrack.Order == null)
                return false;

            // Update shipping status  
            if (deliveryTrack.Order.Shippings != null)
            {
                foreach (var shipping in deliveryTrack.Order.Shippings)
                {
                    shipping.ShippingStatus = "Complete";
                }
            }

            // If the payment method is "Cash on Delivery"  
            if (deliveryTrack.Order.Payments != null)
            {
                foreach (var payment in deliveryTrack.Order.Payments)
                {
                    if (payment.PaymentMethod == "CashOnDelivery")
                    {
                        payment.PaymentStatus = "Complete";
                    }
                }
            }

            return await _amazon.SaveChangesAsync() > 0;
        }





        public async Task<bool> CancelDeliveryAsync(int orderTrackId)
        {
            var deliveryTrack = await _amazon.DeliveryOrderTrack
                .Include(dt => dt.Order)
                    .ThenInclude(o => o.Shippings)
                .Include(dt => dt.Order)
                    .ThenInclude(o => o.Payments)
                .FirstOrDefaultAsync(x => x.OrderTrackId == orderTrackId);

            if (deliveryTrack == null || deliveryTrack.Order == null)
                return false;

            // 1. Cancel the order
            deliveryTrack.Order.OrderStatus = "Canceled";

            // 2. Cancel shipping
            if (deliveryTrack.Order.Shippings != null)
            {
                foreach (var shipping in deliveryTrack.Order.Shippings)
                {
                    shipping.ShippingStatus = "Canceled";
                }
            }

            // 3. Cancel or refund payment
            if (deliveryTrack.Order.Payments != null)
            {
                foreach (var payment in deliveryTrack.Order.Payments)
                {
                    payment.PaymentStatus = payment.PaymentMethod == "CashOnDelivery"
                        ? "Canceled"
                        : "Refund";
                }
            }

            return await _amazon.SaveChangesAsync() > 0;
        }

        public async Task<List<DeliveryTrackDTO>> GetAllDeliveryTracksAsync()
        {
            var deliveryTracks = await _amazon.DeliveryOrderTrack
                .Include(o => o.Order)
                .ThenInclude(u => u.ApplicationUser)
                .Where(dt => dt.DeliveryId != null)
                .Where(dt => dt.Order.OrderStatus == "Shipped")
                .ToListAsync();
            return deliveryTracks.Select(dt => new DeliveryTrackDTO
            {
                OrderID = dt.OrderID,
                DeliveryId = dt.DeliveryId,
                ClientMessege = dt.ClientMessege,
                RequestType = dt.RequestType,
                OrderDate = dt.Order.OrderDate,
                ClientName = dt.Order.ApplicationUser.UserName,
                TotalPrice = dt.Order.TotalAmount,
            }).ToList();
        }

        public async Task<List<DeliveryTrackDTO>> GetAllDeliveryTracksAsyncNull()
        {
            var deliveryTracks = await _amazon.DeliveryOrderTrack
                .Include(o => o.Order)
                .ThenInclude(u => u.ApplicationUser)
                .Where(dt => dt.DeliveryId == null)
                .ToListAsync();

            return deliveryTracks.Select(dt => new DeliveryTrackDTO
            {
                OrderID = dt.OrderID,
                DeliveryId = dt.DeliveryId,
                ClientMessege = dt.ClientMessege,
                RequestType = dt.RequestType,
                OrderDate = dt.Order.OrderDate,
                ClientName = dt.Order.ApplicationUser.UserName,
                TotalPrice = dt.Order.TotalAmount,
            }).ToList();
        }

        public async Task<bool> CancelOrderAndMarkReturnRequestByOrderIdAsync(int orderId)
        {
            var deliveryTrack = await _amazon.DeliveryOrderTrack
                .Include(dt => dt.Order)
                    .ThenInclude(o => o.Shippings)
                .Include(dt => dt.Order)
                    .ThenInclude(o => o.Payments)
                .FirstOrDefaultAsync(x => x.OrderID == orderId);

            if (deliveryTrack == null || deliveryTrack.Order == null)
                return false;

            // 1. تحديث حالة الطلب إلى Canceled
            deliveryTrack.Order.OrderStatus = "Canceled";

            // 2. تعديل نوع الطلب ليكون "إرجاع"
            deliveryTrack.RequestType = 1;

            // 3. تغيير حالة الشحن إلى "Canceled"
            if (deliveryTrack.Order.Shippings != null)
            {
                foreach (var shipping in deliveryTrack.Order.Shippings)
                {
                    shipping.ShippingStatus = "Canceled";
                }
            }

            // 4. تحديث حالة الدفع
            if (deliveryTrack.Order.Payments != null)
            {
                foreach (var payment in deliveryTrack.Order.Payments)
                {
                    if (payment.PaymentMethod == "CashOnDelivery")
                    {
                        bool isShippingComplete = deliveryTrack.Order.Shippings?.Any(s => s.ShippingStatus == "Complete") == true;
                        payment.PaymentStatus = isShippingComplete ? "Refund" : "Canceled";
                    }
                    else
                    {
                        payment.PaymentStatus = "Refund";
                    }
                }
            }

            return await _amazon.SaveChangesAsync() > 0;
        }





   public async Task<DeliveryTrackDTO?> CreateDeliveryTrackByOrderIdAsync(int orderId)
   {
       var order = await _amazon.Orders.FindAsync(orderId);
       if (order == null)
           return null;

       // ✅ تأكد إن الأوردر ملوش Track بالفعل
       bool alreadyTracked = await _amazon.DeliveryOrderTrack.AnyAsync(x => x.OrderID == orderId);
       if (alreadyTracked)
           return null;

       int newTrackId = 1;
       if (await _amazon.DeliveryOrderTrack.AnyAsync())
       {
           newTrackId = await _amazon.DeliveryOrderTrack.MaxAsync(x => x.OrderTrackId) + 1;
       }

       var deliveryTrack = new DeliveryOrderTrack
       {
           OrderTrackId = newTrackId,
           OrderID = orderId,
         
           RequestType = 0
       };

       await _amazon.DeliveryOrderTrack.AddAsync(deliveryTrack);
       await _amazon.SaveChangesAsync();

       return new DeliveryTrackDTO
       {
           OrderID = deliveryTrack.OrderID,
           DeliveryId = deliveryTrack.DeliveryId,
           ClientMessege = deliveryTrack.ClientMessege,
           RequestType = deliveryTrack.RequestType,
            OrderDate = deliveryTrack.Order.OrderDate,
           ClientName = deliveryTrack.Order.ApplicationUser.Name,
           TotalPrice = deliveryTrack.Order.TotalAmount,
       };
   }




        


        public async Task<bool> AssignDeliveryToOrderAsync(int orderId, string deliveryId)
        {
            var deliveryTrack = await _amazon.DeliveryOrderTrack
                .Include(dt => dt.Order)
                    .ThenInclude(o => o.Shippings)
                .FirstOrDefaultAsync(dt => dt.OrderID == orderId);

            if (deliveryTrack == null || deliveryTrack.Order == null)
                return false;

            deliveryTrack.DeliveryId = deliveryId;
            deliveryTrack.Order.OrderStatus = "Shipped";

          
            
                foreach (var shipping in deliveryTrack.Order.Shippings)
                {
                    shipping.ShippingStatus = "Shipped";
                }
            

            return await _amazon.SaveChangesAsync() > 0;
        }



      public async Task UpdateShippingStatus(int orderId , int id,string clientMsg)
        {
            var order= await _amazon.Orders.Include(o => o.Shippings).FirstOrDefaultAsync(o => o.OrderID == orderId);
            if(order != null)
            {
                if (id == 0)
                {
                    //Completed Shipping
                    order.OrderStatus = "Completed";
                    var shippings = order.Shippings;
                    foreach (var shipping in shippings)
                    {
                        shipping.ShippingStatus = "Completed";
                    }
                    var deliveryData = await _amazon.DeliveryOrderTrack.FirstOrDefaultAsync(x => x.OrderID == orderId);
                    if (deliveryData != null)
                    {
                        _amazon.Remove(deliveryData);
                    }
                    await _amazon.SaveChangesAsync();
                }
                else
                {
                    //Incomplete Shipping
                    order.OrderStatus = "Shipped";
                    var shippings = order.Shippings;
                    foreach(var shipping in shippings)
                    {
                        shipping.ShippingStatus = "Shipped";
                    }
                    var deliveryData = await _amazon.DeliveryOrderTrack.FirstOrDefaultAsync(x => x.OrderID == orderId);
                    if (deliveryData != null)
                    {
                        deliveryData.RequestType = 1;
                        deliveryData.ClientMessege = clientMsg;
                    }
                    await _amazon.SaveChangesAsync();
                }
            }
        } 

    }
}
