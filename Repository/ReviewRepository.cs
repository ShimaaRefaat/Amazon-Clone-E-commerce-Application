using Microsoft.EntityFrameworkCore;
using project.DTO.ReviewDTOs;
using project.Interfaces;
using project.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace project.Repository
{
    public class ReviewRepository : GenericRepository<Review>, IReviewRepository
    {
        public ReviewRepository(AmazonCloneDBContext _amazon) : base(_amazon) { }

        // إضافة مراجعة جديدة
        public async Task AddReviewAsync(ReviewDTO reviewDto)
        {
            if (reviewDto == null)
            {
                throw new ArgumentNullException(nameof(reviewDto), "Review data cannot be null.");
            }

            var review = new Review
            {
                Rating = reviewDto.Rating <= 0 ? throw new ArgumentException("Rating must be greater than zero.") : reviewDto.Rating,
                ReviewText = string.IsNullOrEmpty(reviewDto.ReviewText) ? throw new ArgumentException("Review text cannot be empty.") : reviewDto.ReviewText,
                ReviewDate = reviewDto.ReviewDate == default ? System.DateTime.UtcNow : reviewDto.ReviewDate, // إذا كانت القيمة default استخدم الوقت الحالي
                ProductID = reviewDto.ProductID <= 0 ? throw new ArgumentException("Invalid product ID.") : reviewDto.ProductID,
                ApplicationUserId = string.IsNullOrEmpty(reviewDto.ApplicationUserId) ? throw new ArgumentException("ApplicationUserId is required.") : reviewDto.ApplicationUserId
            };

            await amazon.Reviews.AddAsync(review);
            await amazon.SaveChangesAsync();
        }


        // جلب المراجعات لمنتج معين
        public async Task<List<ReviewDTO>> GetReviewsByProductIdAsync(int productId)
        {
            if (productId <= 0)
            {
                throw new ArgumentException("Product ID must be greater than zero.");
            }

            return await amazon.Reviews
                .Where(r => r.ProductID == productId)
                .Select(r => new ReviewDTO
                {
                    Rating = r.Rating ?? 0,  // تعيين القيمة الافتراضية لـ Rating إذا كانت null
                    ReviewText = r.ReviewText,
                    ReviewDate = r.ReviewDate.HasValue ? r.ReviewDate.Value : System.DateTime.UtcNow, // استخدام التاريخ الحالي إذا كان null
                    ProductID = r.ProductID ?? 0,  // تعيين القيمة الافتراضية لـ ProductID إذا كانت null
                    ApplicationUserId = r.ApplicationUserId
                })
                .ToListAsync();
        }
    }
}
