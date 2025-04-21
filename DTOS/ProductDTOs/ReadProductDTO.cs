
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
        public ICollection<ReadReviewsDTO> Reviews { get; set; } = new List<ReadReviewsDTO>();

        public dealsDTO Deal { get; set; }
    }
}
