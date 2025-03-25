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
                ApplicationUserId = reviewDto.ApplicationUserId // ✅ استبدال CustomerID بـ ApplicationUserId
            };

            await amazon.Reviews.AddAsync(review);
            await amazon.SaveChangesAsync();
        }

        // جلب المراجعات لمنتج معين
        public async Task<List<ReviewDTO>> GetReviewsByProductIdAsync(int productId)
        {
            return await amazon.Reviews
                .Where(r => r.ProductID == productId)
                .Select(r => new ReviewDTO
                {
                    Rating = r.Rating ?? 0, // ✅ التأكد من عدم إرجاع null
                    ReviewText = r.ReviewText,
                    ReviewDate = r.ReviewDate ?? System.DateTime.UtcNow, // ✅ إذا كان null يتم إرجاع الوقت الحالي
                    ProductID = r.ProductID ?? 0,
                    ApplicationUserId = r.ApplicationUserId // ✅ تصحيح الحقل
                })
                .ToListAsync();
        }
    }
}
