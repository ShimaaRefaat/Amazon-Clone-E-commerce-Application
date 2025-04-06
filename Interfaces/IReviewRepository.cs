using project.DTO.ReviewDTOs;
using project.Models;

namespace project.Interfaces
{
    public interface IReviewRepository : IGenericRepository<Review>
    {
        Task AddReviewAsync(ReviewDTO reviewDto);
        Task<List<ReviewDTO>> GetReviewsByProductIdAsync(int productId);
    }
}
