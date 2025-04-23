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

public class ShippingDetailsDto
{
    public string ApplicationUserId { get; set; }
    public int ShippingId { get; set; }
    public string ShippingAddress { get; set; }
    public DateTime? ShippingDate { get; set; }
    public int? TrackingNumber { get; set; }
    public string ShippingStatus { get; set; }

    // Order Information
    public int OrderId { get; set; }
    public DateTime? OrderDate { get; set; }
    public string OrderStatus { get; set; }
    public decimal TotalAmount { get; set; }

    // Payment Information
    public string PaymentMethod { get; set; }
    public string PaymentStatus { get; set; }
    public DateTime? PaymentDate { get; set; }

    // Products Information
    public List<ShippingProductItemDto> Products { get; set; } = new List<ShippingProductItemDto>();
}

public class ShippingProductItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string ProductImageUrl { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal SubTotal { get; set; }
}