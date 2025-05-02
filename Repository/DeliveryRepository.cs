using AutoMapper;
using MailKit.Search;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project.DTOS.DeliveryDTO;
using project.Interfaces;
using project.Models;

namespace project.Repository
{
  public class DeliveryRepository
  {
    private readonly AmazonCloneDBContext _amazon;
        private readonly IMapper _mapper;
        private readonly IRefundService _refundService;

        public DeliveryRepository(AmazonCloneDBContext amazon, IRefundService refundService)
    {
            _amazon = amazon;
            _refundService = refundService;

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





        //public async Task<bool> CompleteDeliveryAsync(int orderTrackId)
        //{
        //    // Fetch the specified delivery track  
        //    var deliveryTrack = await _amazon.DeliveryOrderTrack
        //        .Include(dt => dt.Order) // Ensure the order is included  
        //            .ThenInclude(o => o.Shippings)
        //        .Include(dt => dt.Order)
        //            .ThenInclude(o => o.Payments)
        //        .FirstOrDefaultAsync(x => x.OrderTrackId == orderTrackId);

        //    if (deliveryTrack == null || deliveryTrack.Order == null)
        //        return false;

        //    // Update shipping status  
        //    if (deliveryTrack.Order.Shippings != null)
        //    {
        //        foreach (var shipping in deliveryTrack.Order.Shippings)
        //        {
        //            shipping.ShippingStatus = "Complete";
        //        }
        //    }

        //    // If the payment method is "Cash on Delivery"  
        //    if (deliveryTrack.Order.Payments != null)
        //    {
        //        foreach (var payment in deliveryTrack.Order.Payments)
        //        {
        //            if (payment.PaymentMethod == "CashOnDelivery")
        //            {
        //                payment.PaymentStatus = "Complete";
        //            }
        //        }
        //    }

        //    return await _amazon.SaveChangesAsync() > 0;
        //}





        //public async Task<bool> CancelDeliveryAsync(int orderTrackId)
        //{
        //    var deliveryTrack = await _amazon.DeliveryOrderTrack
        //        .Include(dt => dt.Order)
        //            .ThenInclude(o => o.Shippings)
        //        .Include(dt => dt.Order)
        //            .ThenInclude(o => o.Payments)
        //        .FirstOrDefaultAsync(x => x.OrderTrackId == orderTrackId);

        //    if (deliveryTrack == null || deliveryTrack.Order == null)
        //        return false;

        //    // 1. Cancel the order
        //    deliveryTrack.Order.OrderStatus = "Canceled";

        //    // 2. Cancel shipping
        //    if (deliveryTrack.Order.Shippings != null)
        //    {
        //        foreach (var shipping in deliveryTrack.Order.Shippings)
        //        {
        //            shipping.ShippingStatus = "Canceled";
        //        }
        //    }

        //    // 3. Cancel or refund payment
        //    if (deliveryTrack.Order.Payments != null)
        //    {
        //        foreach (var payment in deliveryTrack.Order.Payments)
        //        {
        //            payment.PaymentStatus = payment.PaymentMethod == "CashOnDelivery"
        //                ? "Canceled"
        //                : "Refund";
        //        }
        //    }

        //    return await _amazon.SaveChangesAsync() > 0;
        //}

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

            var payment = await _amazon.Payments.FirstOrDefaultAsync(p => p.OrderID == orderId);
            if (payment != null && payment.PaymentMethod == "CashOnDelivery")
            {
                payment.PaymentStatus = "Pending";
                _amazon.Payments.Update(payment);
            }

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
            var order = await _amazon.Orders
      .Include(o => o.Shippings)
      .Include(o => o.Payments)
      .FirstOrDefaultAsync(o => o.OrderID == orderId);
            var track = await _amazon.DeliveryOrderTrack.FirstOrDefaultAsync(t=>t.OrderID == orderId);
            if (order != null)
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
                    foreach (var payment in order.Payments)
                    {
                        payment.PaymentStatus = "Completed";
                    }

                    if(track.RequestType == 1)
                    {
                        if(order.Payments.Any())
                            _amazon.Payments.RemoveRange(order.Payments);
                        if (order.Shippings.Any())
                            _amazon.Shippings.RemoveRange(order.Shippings);
                        if (order.Transactions.Any())
                            _amazon.Transactions.RemoveRange(order.Transactions);
                        if (order.OrderItems.Any())
                            _amazon.OrderItems.RemoveRange(order.OrderItems);
                        _amazon.Orders.Remove(order);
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
                    var payment = order.Payments.FirstOrDefault();
                    if (payment != null &&
                        !payment.PaymentStatus.Equals("CashOnDelivery", StringComparison.OrdinalIgnoreCase))
                    {
                        var refundResult = await _refundService.ProcessRefundAsync(orderId);
                        // يمكن التعامل مع النتيجة هنا إذا لزم الأمر
                    }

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








        //public async Task<string> HandleClientOrderRequestAsync(int orderId, string clientMessage)
        //{
        //    // 1. جلب الطلب مع الشحنات والمدفوعات والمعاملات
        //    var order = await _amazon.Orders
        //        .Include(o => o.Shippings)
        //        .Include(o => o.Payments)
        //        .Include(o => o.Transactions)
        //        .FirstOrDefaultAsync(o => o.OrderID == orderId);

        //    if (order == null)
        //        return "Order not found.";

        //    // 2. التحقق باستخدام حالة الدفع (PaymentStatus)
        //    var payment = order.Payments.FirstOrDefault();
        //    if (payment == null ||
        //        payment.PaymentStatus.Equals("CashOnDelivery", StringComparison.OrdinalIgnoreCase))
        //    {
        //        return "This action is only for online paid orders.";
        //    }

        //    var status = order.OrderStatus?.ToLower();

        //    // 3. جلب كافة سجلات التتبع المرتبطة
        //    var tracks = await _amazon.DeliveryOrderTrack
        //        .Where(dt => dt.OrderID == orderId)
        //        .ToListAsync();
        //    var refundResult = await _refundService.ProcessRefundAsync(orderId);
        //    // 4. حالة الطلب "pending" ➜ hard delete لكل شيء مع حذف المعاملات أولًا
        //    if (status == "pending")
        //    {

        //        if (status == "pending")
        //        {
        //            // حذف OrderItems
        //            if (order.OrderItems.Any())
        //                _amazon.OrderItems.RemoveRange(order.OrderItems);

        //            // حذف Shippings
        //            if (order.Shippings.Any())
        //                _amazon.Shippings.RemoveRange(order.Shippings);

        //            // حذف Transactions
        //            if (order.Transactions.Any())
        //                _amazon.Transactions.RemoveRange(order.Transactions);

        //            // حذف Payment بعد ضبط حالة Refund
        //            payment.PaymentStatus = "Refund";
        //            _amazon.Payments.Remove(payment);

        //            // حذف DeliveryOrderTrack
        //            if (tracks.Any())
        //                _amazon.DeliveryOrderTrack.RemoveRange(tracks);

        //            // حذف الأوردر نفسه
        //            _amazon.Orders.Remove(order);

        //            await _amazon.SaveChangesAsync();
        //            return "Order and all related data deleted (refund issued).";
        //        }
        //    }

        //    // 5. حالة الطلب "shipped" ➜ تعديل سجل التتبع الأول
        //    if (status == "shipped")
        //    {
        //        var track = tracks.FirstOrDefault();
        //        if (track != null)
        //        {
        //            track.RequestType = 1;
        //            track.ClientMessege = clientMessage;
        //            await _amazon.SaveChangesAsync();
        //            return "Cancellation requested on shipped order.";
        //        }
        //        return "No delivery track found to modify.";
        //    }

        //    // 6. حالة الطلب "completed" ➜ طلب استرجاع (مرة واحدة فقط)
        //    if (status == "Completed")
        //    {
        //        // إذا هناك سجل إرجاع سابق، نتجنّب الإدراج مجددًا
        //        if (tracks.Any(t => t.RequestType == 1))
        //            return "Return request already exists for this order.";

        //        // خلاف ذلك، نضيف سجل إرجاع جديد
        //        int newId = 1;
        //        if (tracks.Any())
        //            newId = tracks.Max(t => t.OrderTrackId) + 1;

        //        var returnTrack = new DeliveryOrderTrack
        //        {
        //            OrderTrackId = newId,
        //            OrderID = orderId,
        //            RequestType = 1,
        //            ClientMessege = clientMessage,
        //            DeliveryId = null
        //        };


        //        await _amazon.DeliveryOrderTrack.AddAsync(returnTrack);
        //        await _amazon.SaveChangesAsync();
        //        return "Return request created for completed order.";
        //    }

        //    return "Order status not eligible for client request.";
        //}























        public async Task CancelOrderPaied(int OrderId, string clientMessage)
        {
            var order = await _amazon.Orders
                .Include(p => p.Payments)
                .Include(s => s.Shippings)
                .Include(t => t.Transactions)
                .Include(i => i.OrderItems)
                .FirstOrDefaultAsync(o => o.OrderID == OrderId);

            var track = await _amazon.DeliveryOrderTrack.FirstOrDefaultAsync(t => t.OrderID == OrderId);

            if (order != null)
            {
                switch (order.OrderStatus)
                {
                    case "Pending":
                        if (order.OrderItems.Any())
                            _amazon.OrderItems.RemoveRange(order.OrderItems);
                        if (order.Shippings.Any())
                            _amazon.Shippings.RemoveRange(order.Shippings);
                        if (order.Transactions.Any())
                            _amazon.Transactions.RemoveRange(order.Transactions);
                        if (order.Payments.Any())
                            _amazon.Payments.RemoveRange(order.Payments);
                        if (track != null)
                            _amazon.DeliveryOrderTrack.Remove(track);
                        _amazon.Orders.Remove(order);
                        await _amazon.SaveChangesAsync();
                        break;

                    case "Shipped":
                        var deliveryOrder = await _amazon.DeliveryOrderTrack.FirstOrDefaultAsync(odt => odt.OrderID == OrderId);
                        if (deliveryOrder != null)
                        {
                            deliveryOrder.RequestType = 1;
                            await _amazon.SaveChangesAsync();
                        }
                        break;

                    case "Completed":
                        DeliveryOrderTrack newTrack = new DeliveryOrderTrack()
                        {
                            OrderTrackId = _amazon.DeliveryOrderTrack.Any() ? _amazon.DeliveryOrderTrack.Max(d => d.OrderTrackId) + 1 : 1,
                            OrderID = OrderId,
                            RequestType = 1,
                            ClientMessege = clientMessage,
                            DeliveryId = null
                        };
                        await _amazon.DeliveryOrderTrack.AddAsync(newTrack);
                        await _amazon.SaveChangesAsync();
                        break;
                }
            }
        }
























        public async Task HandleClientOrderRequestAsync(int OrderId, string clientMessage)
        {
            var order = await _amazon.Orders
                .Include(p => p.Payments)
                .Include(s => s.Shippings)
                .Include(t => t.Transactions)
                .Include(i => i.OrderItems)
                .FirstOrDefaultAsync(o => o.OrderID == OrderId);

            var track = await _amazon.DeliveryOrderTrack.FirstOrDefaultAsync(t => t.OrderID == OrderId);

            var refundResult = await _refundService.ProcessRefundAsync(OrderId);

            if (order != null)
            {
                switch (order.OrderStatus)
                {
                    case "Pending":
                        if (order.OrderItems.Any())
                            _amazon.OrderItems.RemoveRange(order.OrderItems);
                        if (order.Shippings.Any())
                            _amazon.Shippings.RemoveRange(order.Shippings);
                        if (order.Transactions.Any())
                            _amazon.Transactions.RemoveRange(order.Transactions);
                        if (order.Payments.Any())
                            _amazon.Payments.RemoveRange(order.Payments);
                        if (track != null)
                            _amazon.DeliveryOrderTrack.Remove(track);
                        _amazon.Orders.Remove(order);
                        await _amazon.SaveChangesAsync();
                        break;

                    case "Shipped":
                        var deliveryOrder = await _amazon.DeliveryOrderTrack.FirstOrDefaultAsync(odt => odt.OrderID == OrderId);
                        if (deliveryOrder != null)
                        {
                            deliveryOrder.RequestType = 1;
                            await _amazon.SaveChangesAsync();
                        }
                        break;

                    case "Completed":
                        DeliveryOrderTrack newTrack = new DeliveryOrderTrack()
                        {
                            OrderTrackId = _amazon.DeliveryOrderTrack.Any() ? _amazon.DeliveryOrderTrack.Max(d => d.OrderTrackId) + 1 : 1,
                            OrderID = OrderId,
                            RequestType = 1,
                            ClientMessege = clientMessage,
                            DeliveryId = null
                        };
                        await _amazon.DeliveryOrderTrack.AddAsync(newTrack);
                        await _amazon.SaveChangesAsync();
                        break;
                }
            }
        }


















        //public async Task CancelationOrderCash(int orderId, string clientMessage)
        //{
        //    var order = await _amazon.Orders
        //        .Include(o => o.OrderItems)
        //        .Include(o => o.Payments)
        //        .Include(o => o.Shippings)
        //        .Include(o => o.Transactions)
        //        .FirstOrDefaultAsync(o => o.OrderID == orderId);

        //    if (order == null)
        //        return;

        //    var payment = order.Payments.FirstOrDefault();
        //    if (payment == null || payment.PaymentMethod != "CashOnDelivery")
        //        return;

        //    var status = order.OrderStatus?.ToLower();

        //    // جلب التراكات المرتبطة
        //    var tracks = await _amazon.DeliveryOrderTrack
        //        .Where(x => x.OrderID == orderId)
        //        .ToListAsync();

        //    if (status == "pending")
        //    {
        //        // حذف OrderItems
        //        if (order.OrderItems.Any())
        //            _amazon.OrderItems.RemoveRange(order.OrderItems);

        //        // حذف Shippings
        //        if (order.Shippings.Any())
        //            _amazon.Shippings.RemoveRange(order.Shippings);

        //        // حذف Transactions
        //        if (order.Transactions.Any())
        //            _amazon.Transactions.RemoveRange(order.Transactions);

        //        // حذف Payments
        //        if (order.Payments.Any())
        //            _amazon.Payments.RemoveRange(order.Payments);

        //        // حذف DeliveryTracks
        //        if (tracks.Any())
        //            _amazon.DeliveryOrderTrack.RemoveRange(tracks);

        //        // حذف الطلب نفسه
        //        _amazon.Orders.Remove(order);

        //        await _amazon.SaveChangesAsync();
        //    }
        //    else if (status == "shipped")
        //    {
        //        var deliveryTrack = tracks.FirstOrDefault();
        //        if (deliveryTrack != null)
        //        {
        //            deliveryTrack.RequestType = 1;
        //            deliveryTrack.ClientMessege = clientMessage;
        //            await _amazon.SaveChangesAsync();
        //        }
        //    }
        //    else if (status == "Completed")
        //    {
        //        // لو فيه Track موجود بنفس الطلب، نتجنب التكرار
        //        var exists = tracks.Any(x => x.RequestType == 1);
        //        if (exists)
        //            return;

        //        // نحسب الـ ID الجديد
        //        int newId = 1;
        //        if (tracks.Any())
        //            newId = tracks.Max(t => t.OrderTrackId) + 1;

        //        var newTrack = new DeliveryOrderTrack
        //        {
        //            OrderTrackId = newId,
        //            OrderID = orderId,
        //            RequestType = 1,
        //            DeliveryId = null,
        //            ClientMessege = clientMessage
        //        };

        //        await _amazon.DeliveryOrderTrack.AddAsync(newTrack);
        //        await _amazon.SaveChangesAsync();
        //    }
        //}




    }

}
