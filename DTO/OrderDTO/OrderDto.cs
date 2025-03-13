namespace project.DTO.OrderDTO
{
    
        public class OrderDto
        {
        public DateTime? OrderDate { get; set; }
        public string OrderStatus { get; set; }
        public decimal? TotalAmount { get; set; }
        public int? CustomerID { get; set; }
        public List<OrderItemDto> Items { get; set; }



    }
    }