
using project.DTO.ReviewsDTO;
using project.DTOS.ProductAttribute;
using project.DTOS.ProductDTOs;
using project.DTOS.ReviewsDTOS;
using project.Models;

namespace project.DTO.ProductDTOs
{
    public class ReadProductDTO :AddProductDTO
    {
        public int ProductID { get; set; }
        //public string Name { get; set; }
        //public decimal? Price { get; set; }
        //public decimal? PriceAfterDiscount { get; set; }
        //public string Descreption { get; set; }
        //public int? StockQuantity { get; set; }
        //public decimal? Rating { get; set; }
        //public string ImgCover { get; set; }

        //public ICollection<ReadProductImageDTO> ProductImages { get; set; } = new List<ReadProductImageDTO>();
        public ICollection<ReadReviewsDTO> Reviews { get; set; } = new List<ReadReviewsDTO>();

        //public ICollection<ReadProductAttributeDTO> product_Attributes { get; set; } =  new List<ReadProductAttributeDTO>();




    }
}
