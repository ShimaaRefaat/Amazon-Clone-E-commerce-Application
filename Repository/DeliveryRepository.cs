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

  }
}
