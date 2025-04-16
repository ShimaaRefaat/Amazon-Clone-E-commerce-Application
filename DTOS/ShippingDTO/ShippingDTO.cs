namespace project.DTOS.ShippingDTO;

public class ShippingDTO
{
    public int? ShippingID { get; set; }
    public string ShippingAddress { get; set; }
    public DateTime? ShippingDate { get; set; }
    public int? TrackingNumber { get; set; }
    public string ShippingStatus { get; set; }
    public int? OrderID { get; set; }
}

