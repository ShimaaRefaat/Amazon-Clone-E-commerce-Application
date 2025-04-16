using project.DTO.ReviewsDTO;
using project.DTOS.ProductAttribute;

namespace project.DTOS.ProductDTOs
{
    public class UpdateProductDTO : AddProductDTO
    {
        public int ProductID { get; set; }
       
    }
}
