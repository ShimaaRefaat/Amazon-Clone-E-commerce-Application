using System.ComponentModel.DataAnnotations;

namespace project.DTOS.DeliveryDTO
{
  public class UpdateDeliveryTrack
  {
    public int OrderTrackId { get; set; }
   
    public int OrderID { get; set; }

    public string? DeliveryId { get; set; }

    [StringLength(550)]
    public string ClientMessege { get; set; }
  }
}
