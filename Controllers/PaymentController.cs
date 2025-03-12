using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using project.DTO.PaymentDTO;
using project.Models;
using project.Repository;
using project.UnitOfWorks;

namespace project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        UnitOfWork unit;
        IMapper mapper;
        PaymentRepository repository;

        public PaymentController(UnitOfWork _unit, IMapper _mapper, PaymentRepository _repository)
        {
            unit = _unit;
            mapper = _mapper;
            repository = _repository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            List<GetPaymentDTO> paymentDto = mapper.Map<List<GetPaymentDTO>>(unit.PaymentRepo.GetAll());
            if (paymentDto == null) return NotFound();
            return Ok(paymentDto);
        }

        [HttpPost]
        public IActionResult Add(AddPaymentDTO paymentDto)
        {
            if (paymentDto == null) return BadRequest();
            if (!ModelState.IsValid) return BadRequest(ModelState);
            Payment newPayment = mapper.Map<Payment>(paymentDto);
            unit.PaymentRepo.Add(newPayment);
            unit.Save();
            return Ok(newPayment);
        }

        [HttpPut]
        public IActionResult Update(UpdatePaymentDTO updatePaymentDTO)
        {
            if (updatePaymentDTO == null) return BadRequest();
            if (!ModelState.IsValid) return BadRequest();

            // جلب الكيان الحالي من قاعدة البيانات
            Payment existingPayment = repository.GetById(updatePaymentDTO.PaymentId);
            if (existingPayment == null) return NotFound();

            // تحديث الخصائص المطلوبة فقط
            existingPayment.PaymentMethod = updatePaymentDTO.PaymentMethod;
            existingPayment.PaymentStatus = updatePaymentDTO.PaymentStatus;
            existingPayment.PaymentDate = updatePaymentDTO.PaymentDate;

            // تحديث الكيان في قاعدة البيانات
            unit.PaymentRepo.Update(existingPayment);
            unit.Save();

            return Ok();
        }




        [HttpDelete]
        public IActionResult Delete(int id)
        {
            Payment payment = repository.GetById(id);
            if (payment == null) return NotFound();
            unit.PaymentRepo.Delete(id);
            unit.Save();
            return Ok();
        }
    }
}
