namespace project.DTO.WishListDTO
{
    
        public class WishlistDto
        {
            public int WishlistID { get; set; } 
            public int? CustomerId { get; set; }
            public List<WishlistItemDto> Items { get; set; }
        }

       
    
}
