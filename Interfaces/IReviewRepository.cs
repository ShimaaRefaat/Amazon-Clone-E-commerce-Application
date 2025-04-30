using project.DTO.ReviewDTOs;
using project.DTOS.ReviewsDTOS;
using project.Models;

namespace project.Interfaces
{
    public interface IReviewRepository : IGenericRepository<Review>
    {
        Task AddOrUpdateReviewAsync(ReviewDTO reviewDto);
        Task<List<ReadReviewsDTO>> GetReviewsByProductIdAsync(int productId); // تعديل النوع هنا
    }
}
