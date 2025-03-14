using Microsoft.AspNetCore.Mvc;
using project.DTO.ReviewDTOs;
using project.UnitOfWorks;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly UnitOfWork unitOfWork;

        public ReviewController(UnitOfWork _unitOfWork)
        {
            unitOfWork = _unitOfWork;
        }

        // إضافة مراجعة جديدة
        [HttpPost("add")]
        public async Task<IActionResult> AddReview([FromBody] ReviewDTO reviewDto)
        {
            if (reviewDto == null)
                return BadRequest("Invalid review data");

            await unitOfWork.ReviewRepo.AddReviewAsync(reviewDto);
            unitOfWork.Save(); // حفظ التغييرات
            return Ok("Review added successfully");
        }

        // جلب كل المراجعات لمنتج معين
        [HttpGet("{productId}")]
        public async Task<ActionResult<List<ReviewDTO>>> GetReviewsByProduct(int productId)
        {
            var reviews = await unitOfWork.ReviewRepo.GetReviewsByProductIdAsync(productId);
            if (reviews == null || reviews.Count == 0)
                return NotFound("No reviews found for this product");

            return Ok(reviews);
        }
    }
}
