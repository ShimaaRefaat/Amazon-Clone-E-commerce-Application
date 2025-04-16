namespace project.DTOS.OrderItemsDto
{
    public class OrderItemDto
    {
        public int OrderitemId { get; set; }
        public int? Quantity { get; set; }
        public decimal? SubTotal { get; set; }
        public int? ProductID { get; set; }
        public string ProductName { get; set; }
        public string ProductImageUrl { get; set; }
    }
}
