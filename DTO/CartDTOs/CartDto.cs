namespace project.DTO.CartDTOs
{
    public class CartDto
    {
        public int CartID { get; set; }
        public int CustomerId { get; set; }
        public List<CartItemDto> Items { get; set; }
    }
}
