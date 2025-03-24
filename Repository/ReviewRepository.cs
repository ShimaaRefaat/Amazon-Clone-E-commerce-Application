using Microsoft.EntityFrameworkCore;
using project.DTO.ReviewDTOs;
using project.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace project.Repository
{
    public class ReviewRepository : GenericRepository<Review>
    {
        public ReviewRepository(AmazonCloneDBContext _amazon) : base(_amazon) { }

        // إضافة مراجعة جديدة
        public async Task AddReviewAsync(ReviewDTO reviewDto)
        {
            var review = new Review
            {
                Rating = reviewDto.Rating,
                ReviewText = reviewDto.ReviewText,
                ReviewDate = System.DateTime.UtcNow,
                ProductID = reviewDto.ProductID,
                CustomerID = reviewDto.CustomerID
            };

            await amazon.Reviews.AddAsync(review);
            await amazon.SaveChangesAsync();
        }

        public async Task<List<ReviewDTO>> GetReviewsByProductIdAsync(int productId)
        {
            return await amazon.Reviews
                .Where(r => r.ProductID == productId)
                .Select(r => new ReviewDTO
                {
                    Rating = r.Rating,
                    ReviewText = r.ReviewText,
                    ReviewDate = r.ReviewDate,
                    ProductID = r.ProductID ?? 0,  
                    CustomerID = r.CustomerID ?? 0 
                })
                .ToListAsync();
        }

    }
}
