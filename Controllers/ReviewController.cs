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

        [HttpPost("add-or-update")]
        public async Task<IActionResult> AddOrUpdateReview([FromBody] ReviewDTO reviewDto)
        {
            if (reviewDto == null)
                return BadRequest("Invalid review data");

            await _repository.AddOrUpdateReviewAsync(reviewDto);
            return Ok(new { message = "Review added or updated successfully" });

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
