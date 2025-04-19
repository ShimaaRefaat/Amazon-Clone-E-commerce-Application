using project.DTO.ReviewsDTO;
using project.DTOS.ProductAttribute;

namespace project.DTOS.ProductDTOs
{
    public class AddProductDTO
    {
        public string Name { get; set; }
        public decimal? Price { get; set; }
        public decimal? PriceAfterDiscount { get; set; }
        public string Descreption { get; set; }
        public int? StockQuantity { get; set; }
        public decimal? Rating { get; set; }
        public string ImgCover { get; set; }
      
        public string SellerName { get; set; }
        public string SubCategoryName { get; set; }
        public ICollection<ReadProductImageDTO> ProductImages { get; set; } = new List<ReadProductImageDTO>();
        //public ICollection<ReadProductAttributeDTO> product_Attributes { get; set; } = new List<ReadProductAttributeDTO>();
    }
}

