namespace project.DTO.CartDTOs
{

    public class CartItemDto
    {
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }  
        public string ImgCover { get; set; }

        public decimal DiscountPercentage { get; set; }   
        public decimal PriceAfterDiscount { get; set; }   
        public decimal TotalAfterDiscount { get; set; }     
    }
}
