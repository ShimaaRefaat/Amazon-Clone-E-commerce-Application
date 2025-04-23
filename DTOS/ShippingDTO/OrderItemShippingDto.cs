namespace project.DTOS.ShippingDTO
{
    public class OrderItemShippingDto
    {
        public int OrderItemId { get; set; }
        public int Quantity { get; set; }
        public decimal SubTotal { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductImageUrl { get; set; }
    }

    //public class ShippingDetailsDto
    //{
    //    public int ShippingId { get; set; }
    //    public string ShippingStatus { get; set; }
    //    public DateTime ShippingDate { get; set; }
    //    public string Address { get; set; }
    //    public List<OrderItemShippingDto> OrderItems { get; set; }
    //}
}
