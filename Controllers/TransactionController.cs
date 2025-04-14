using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using project.DTOS.TransactionDTO;
using project.Models;
using project.UnitOfWorks;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private readonly UnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public TransactionController(UnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // جلب جميع المعاملات
        [HttpGet]
        public async Task<IActionResult> GetTransactions()
        {
            var transactions = await _unitOfWork.TransactionRepository.GetAllAsync();
            return Ok(_mapper.Map<IEnumerable<TransactionDto>>(transactions));
        }

        // جلب معاملة حسب الـ ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var transaction = await _unitOfWork.TransactionRepository.GetByIdAsync(id);
            if (transaction == null)
                return NotFound();

            return Ok(_mapper.Map<TransactionDto>(transaction));
        }
   

    }
}
