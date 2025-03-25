namespace project.DTO.CartDTOs
{
    public class CartDto
    {
        public int CartID { get; set; }
        public string ApplicationUserId { get; set; }
        public List<CartItemDto> Items { get; set; }
    }
}
