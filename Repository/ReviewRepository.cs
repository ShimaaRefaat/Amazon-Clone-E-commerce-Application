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

        // إضافة مراجعة جديدة
        public async Task AddReviewAsync(ReviewDTO reviewDto)
        {
            if (reviewDto == null)
                throw new ArgumentNullException(nameof(reviewDto), "Review data cannot be null.");

            // جلب اسم المستخدم تلقائيًا باستخدام ApplicationUserId
            var user = await amazon.Users.FindAsync(reviewDto.ApplicationUserId);
            if (user == null)
                throw new ArgumentException("User not found with the given ApplicationUserId.");

            var review = new Review
            {
                Rating = reviewDto.Rating <= 0 ? throw new ArgumentException("Rating must be greater than zero.") : reviewDto.Rating,
                ReviewText = string.IsNullOrEmpty(reviewDto.ReviewText) ? throw new ArgumentException("Review text cannot be empty.") : reviewDto.ReviewText,
                ReviewDate = reviewDto.ReviewDate == default ? DateTime.UtcNow : reviewDto.ReviewDate,
                ProductID = reviewDto.ProductID <= 0 ? throw new ArgumentException("Invalid product ID.") : reviewDto.ProductID,
                ApplicationUserId = reviewDto.ApplicationUserId
            };

            await amazon.Reviews.AddAsync(review);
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
                .Where(o => o.OrderItems.Any(oi => oi.ProductID == productId && o.OrderStatus == "Success"))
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
