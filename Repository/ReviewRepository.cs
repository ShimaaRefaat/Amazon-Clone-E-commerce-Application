using Microsoft.EntityFrameworkCore;
using project.DTO.ReviewDTOs;
using project.DTOS.ReviewsDTOS;
using project.Interfaces;
using project.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace project.Repository
{
    public class ReviewRepository : GenericRepository<Review>, IReviewRepository
    {
        public ReviewRepository(AmazonCloneDBContext _amazon) : base(_amazon) { }

        public async Task AddOrUpdateReviewAsync(ReviewDTO reviewDto)
        {
            if (reviewDto == null)
                throw new ArgumentNullException(nameof(reviewDto));

            var existingReview = await amazon.Reviews
                .FirstOrDefaultAsync(r => r.ProductID == reviewDto.ProductID && r.ApplicationUserId == reviewDto.ApplicationUserId);

            if (existingReview != null)
            {
                // تحديث التعليق القديم
                existingReview.Rating = reviewDto.Rating;
                existingReview.ReviewText = reviewDto.ReviewText;
                existingReview.ReviewDate = DateTime.UtcNow;
                amazon.Reviews.Update(existingReview);
            }
            else
            {
                // إضافة تعليق جديد
                var user = await amazon.Users.FindAsync(reviewDto.ApplicationUserId);
                if (user == null)
                    throw new ArgumentException("User not found.");

                var newReview = new Review
                {
                    Rating = reviewDto.Rating,
                    ReviewText = reviewDto.ReviewText,
                    ReviewDate = DateTime.UtcNow,
                    ProductID = reviewDto.ProductID,
                    ApplicationUserId = reviewDto.ApplicationUserId
                };

                await amazon.Reviews.AddAsync(newReview);
            }

            await amazon.SaveChangesAsync();
        }


        // جلب المراجعات حسب المنتج مع اسم المستخدم
        public async Task<List<ReadReviewsDTO>> GetReviewsByProductIdAsync(int productId)
        {
            if (productId <= 0)
                throw new ArgumentException("Product ID must be greater than zero.");

            // جلب المراجعات مع اسم المستخدم
            var reviews = await amazon.Reviews
                .Include(r => r.ApplicationUser)
                .Where(r => r.ProductID == productId)
                .ToListAsync();

            // جلب جميع الأوردرات للمستخدمين الذين قاموا بمراجعة المنتج
            var orders = await amazon.Orders
                .Include(o => o.OrderItems)
                .Where(o => o.OrderItems.Any(oi => oi.ProductID == productId && o.OrderStatus == "Completed"))
                .ToListAsync();

            var reviewDtos = reviews.Select(r => new ReadReviewsDTO
            {
                Rating = r.Rating ?? 0,
                ReviewText = r.ReviewText,
                ReviewDate = r.ReviewDate ?? DateTime.UtcNow,
                UserName = r.ApplicationUser.UserName,
                IsValidPurchaser = orders.Any(o => o.ApplicationUserId == r.ApplicationUserId)
            }).ToList();

            return reviewDtos;
        }

    }
}
