namespace project.DTO.OrderDTO
{

    public class OrderDto
    {
        public int OrderID { get; set; }
        public DateTime? OrderDate { get; set; }
        public string OrderStatus { get; set; }
        public decimal? TotalAmount { get; set; }
        public string ApplicationUserId { get; set; }

        public List<OrderItemDto> Items { get; set; }
    }
}