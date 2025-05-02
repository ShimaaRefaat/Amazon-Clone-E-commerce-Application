using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol.Core.Types;
using project.DTOS.DeliveryDTO;
using project.Models;
using project.Repository;

namespace project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeliveryController : ControllerBase
    {
        public readonly DeliveryRepository deliveryRepository;
        private readonly AmazonCloneDBContext _amazon;

        public DeliveryController(DeliveryRepository _deliveryRepository , AmazonCloneDBContext amazon)
        {
            deliveryRepository = _deliveryRepository;
            _amazon = amazon;
        }

        [HttpPost]
        public async Task<IActionResult> AddDeliveryTrack([FromBody] DeliveryTrackDTO deliveryOrderTrack)
        {
            if (deliveryOrderTrack == null)
                return BadRequest("Invalid Delivery Data .");

            var result = await deliveryRepository.AddDeliveryTrackAsync(deliveryOrderTrack);

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDeliveryTrack(int id, [FromBody] UpdateDeliveryTrack deliveryOrderTrack)
        {
            if (deliveryOrderTrack == null)
                return BadRequest("Invalid Delivery Data .");
            var result = await deliveryRepository.UpdateDeliveryTrackAsync(deliveryOrderTrack);
            if (!result)
                return NotFound("Delivery not found.");
            return Ok("Delivery updated successfully.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDeliveryTrack(int id)
        {
            var result = await deliveryRepository.DeleteDeliveryTrackAsync(id);
            if (!result)
                return NotFound("Delivery not found.");
            return Ok("Delivery deleted successfully.");
        }

        //[HttpPut("complete-delivery/{orderTrackId}")]
        //public async Task<IActionResult> CompleteDelivery(int orderTrackId)
        //{
        //    var result = await deliveryRepository.CompleteDeliveryAsync(orderTrackId);
        //    if (!result)
        //        return NotFound("Delivery track not found or order missing.");

        //    return Ok("Delivery and related statuses updated to Complete.");
        //}


        //[HttpPut("cancel-delivery/{orderTrackId}")]
        //public async Task<IActionResult> CancelDelivery(int orderTrackId)
        //{
        //    var result = await deliveryRepository.CancelDeliveryAsync(orderTrackId);
        //    if (!result)
        //        return NotFound("Delivery track not found or order missing.");
        //    return Ok("Order, shipping, and payment statuses updated to canceled/refund.");
        //}

        [HttpGet("GetDeliveryNull")]

        public async Task<IActionResult> GetDeliveryNull()
        {

            var result = await deliveryRepository.GetAllDeliveryTracksAsyncNull();
            if (result == null)
                return NotFound("No deliveries found.");
            return Ok(result);
        }

        [HttpGet("GetDelivery")]
        public async Task<IActionResult> GetDelivery()
        {
            var result = await deliveryRepository.GetAllDeliveryTracksAsync();
            if (result == null)
                return NotFound("No deliveries found.");
            return Ok(result);

        }


        [HttpPut("cancel-order-by-id/{orderId}")]
        public async Task<IActionResult> CancelOrderById(int orderId)
        {
            var result = await deliveryRepository.CancelOrderAndMarkReturnRequestByOrderIdAsync(orderId);
            if (!result)
                return NotFound("No delivery track or order found for the given order ID.");
            return Ok("Order cancelled and marked as return request.");

        }


        [HttpPut("assign-delivery/{orderId}/{deliveryId}")]

        public async Task<IActionResult> AssignDelivery(int orderId, string deliveryId)

        {
            var success = await deliveryRepository.AssignDeliveryToOrderAsync(orderId, deliveryId);
            if (!success)
                return NotFound("Order or delivery track not found.");

            return Ok( new { message = "Delivery assigned and statuses updated to 'Shipped'." } );
        }


        [HttpPost("create-track/{orderId}")]
        public async Task<IActionResult> CreateTrackForOrder(int orderId)
        {
            var result = await deliveryRepository.CreateDeliveryTrackByOrderIdAsync(orderId);
            if (result == null)
                return NotFound("Order not found.");


            return Ok(result);
        }







        //[HttpPost("client-request/{orderId}")]
        //public async Task<IActionResult> ClientRequest(int orderId, [FromBody] string clientMessage)
        //{
        //    var resultMessage = await deliveryRepository.HandleClientOrderRequestAsync(orderId, clientMessage);
        //    if (resultMessage == "Order not found.")
        //        return NotFound(resultMessage);

        //    if (resultMessage.StartsWith("This action is only"))
        //        return BadRequest(resultMessage);

        //    return Ok(resultMessage);
        //    }
            
            
            
            

        [HttpPut("UpdateOrderTrackStatus/{OrderId}/{Id}/{ClientMsg}")]
        public async Task<ActionResult> UpdateOrderTrackStatus(int OrderId, int Id ,string ClientMsg)
        {
            if (OrderId == 0)
                return BadRequest(new { Message = "Invalid Order Id" });
            await deliveryRepository.UpdateShippingStatus(OrderId, Id, ClientMsg);
            return Ok();

        }



        //[HttpPost("cash-request/{orderId}")]
        //public async Task<IActionResult> ClientCashOrderRequest(int orderId, [FromBody] string clientMessage)
        //{
        //    try
        //    {
        //        await deliveryRepository.CancelationOrderCash(orderId, clientMessage);
        //        return Ok("Your cancellation request for cash order has been processed.");
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { message = "An error occurred while processing your request.", details = ex.Message });
        //    }
        //}






























        [HttpPost("client-request/{orderId}/{clientMessage}")]
        public async Task<IActionResult> HandleClientOrderRequest(
            [FromRoute] int orderId,
            [FromRoute] string clientMessage)
        {
            try
            {
                var decodedMessage = Uri.UnescapeDataString(clientMessage);

                var order = await _amazon.Orders
                    .Include(o => o.OrderItems)
                    .Include(o => o.Payments)
                    .Include(o => o.Shippings)
                    .FirstOrDefaultAsync(o => o.OrderID == orderId);

                if (order == null)
                    return NotFound(new { success = false, message = "Order not found." });
                if (order.Payments == null || !order.Payments.Any())
                {
                    await deliveryRepository.CancelOrderPaied(orderId, decodedMessage);

                    return Ok(new
                    {
                        success = true,
                        message = "Order without payment has been canceled successfully",
                        data = new { orderId }
                    });
                }

                var payment = order.Payments.FirstOrDefault();

                if (payment.PaymentMethod?.Equals("CashOnDelivery", StringComparison.OrdinalIgnoreCase) == true)
                {
                    await deliveryRepository.CancelOrderPaied(orderId, decodedMessage);
                    return Ok(new
                    {
                        success = true,
                        message = "Cash order handled successfully",
                        data = new { orderId }
                    });
                }

                await deliveryRepository.HandleClientOrderRequestAsync(orderId, decodedMessage);
                return Ok(new
                {
                    success = true,
                    message = "Refund request processed successfully",
                    data = new { orderId }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }










    }
}

