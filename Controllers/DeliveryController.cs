using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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
        public DeliveryController(DeliveryRepository _deliveryRepository)
        {
            deliveryRepository = _deliveryRepository;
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

        [HttpPut("complete-delivery/{orderTrackId}")]
        public async Task<IActionResult> CompleteDelivery(int orderTrackId)
        {
            var result = await deliveryRepository.CompleteDeliveryAsync(orderTrackId);
            if (!result)
                return NotFound("Delivery track not found or order missing.");

            return Ok("Delivery and related statuses updated to Complete.");
        }


        [HttpPut("cancel-delivery/{orderTrackId}")]
        public async Task<IActionResult> CancelDelivery(int orderTrackId)
        {
            var result = await deliveryRepository.CancelDeliveryAsync(orderTrackId);
            if (!result)
                return NotFound("Delivery track not found or order missing.");
            return Ok("Order, shipping, and payment statuses updated to canceled/refund.");
        }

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







        [HttpPost("client-request/{orderId}")]
        public async Task<IActionResult> ClientRequest(int orderId, [FromBody] string clientMessage)
        {
            var resultMessage = await deliveryRepository.HandleClientOrderRequestAsync(orderId, clientMessage);
            if (resultMessage == "Order not found.")
                return NotFound(resultMessage);

            if (resultMessage.StartsWith("This action is only"))
                return BadRequest(resultMessage);

            return Ok(resultMessage);
            }
            
            
            
            

        [HttpPut("UpdateOrderTrackStatus/{OrderId}/{Id}/{ClientMsg}")]
        public async Task<ActionResult> UpdateOrderTrackStatus(int OrderId, int Id ,string ClientMsg)
        {
            if (OrderId == 0)
                return BadRequest(new { Message = "Invalid Order Id" });
            await deliveryRepository.UpdateShippingStatus(OrderId, Id, ClientMsg);
            return Ok();

        }
    }
}

