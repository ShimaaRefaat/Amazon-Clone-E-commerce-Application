using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol.Core.Types;
using project.DTO.ReviewDTOs;
using project.Repository;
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
     private readonly IMapper _mapper;
       private readonly ReviewRepository _repository;

        public ReviewController(UnitOfWork _unitOfWork, IMapper mapper, ReviewRepository repository)
        {
            unitOfWork = _unitOfWork;
            _mapper = mapper;
            _repository = repository;

        }

        // إضافة مراجعة جديدة
        [HttpPost("add")]
        public async Task<IActionResult> AddReview([FromBody] ReviewDTO reviewDto)
        {
            if (reviewDto == null)
                return BadRequest("Invalid review data");

            await unitOfWork.reviewRepo.AddReviewAsync(reviewDto);
            await unitOfWork.SaveAsync(); // حفظ التغييرات
            return Ok("Review added successfully");
        }

        // جلب كل المراجعات لمنتج معين
        [HttpGet("{productId}")]
        public async Task<ActionResult<List<ReviewDTO>>> GetReviewsByProduct(int productId)
        {
            var reviews = await unitOfWork.reviewRepo.GetReviewsByProductIdAsync(productId);
            if (reviews == null || reviews.Count == 0)
                return NotFound("No reviews found for this product");

            return Ok(reviews);
        }
    }
}
