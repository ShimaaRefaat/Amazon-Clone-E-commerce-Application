using AutoMapper;
using Microsoft.AspNetCore.Mvc;
//using project.DTO.PaymentDto;
using project.DTOS.PaymentDto;
using project.Models;
using project.Services;
using project.UnitOfWorks;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

[Route("api/payments")]
[ApiController]
public class PaymentController : ControllerBase
{
    private readonly UnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly PayPalService _payPalService;

    public PaymentController(UnitOfWork unitOfWork, IMapper mapper, PayPalService payPalService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _payPalService = payPalService;
    }

    // إنشاء دفعة جديدة
    [HttpPost("create")]
    public async Task<IActionResult> CreatePayment([FromBody] CreatePaymentDto paymentDto)
    {
        // جلب الطلب باستخدام OrderID
        var order = await _unitOfWork.OrderRepo.GetByIdAsync(paymentDto.OrderID);
        if (order == null)
            return NotFound("Order not found.");

        // إنشاء دفعة جديدة
        var payment = _mapper.Map<Payment>(paymentDto);
        payment.PaymentStatus = "Success"; // تعيين حالة الدفع إلى "Success"
        payment.PaymentDate = DateTime.UtcNow; // تعيين تاريخ الدفع
        payment.ApplicationUserId = order.ApplicationUserId; // تعيين CustomerID من الطلب

        await _unitOfWork.PaymentRepository.AddAsync(payment);
        _unitOfWork.SaveAsync();

        return Ok(_mapper.Map<PaymentDto>(payment));
    }

    // جلب جميع المدفوعات
    [HttpGet]
    public async Task<IActionResult> GetPayments()
    {
        var payments = await _unitOfWork.PaymentRepository.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<PaymentDto>>(payments));
    }

    // جلب دفعة حسب الـ ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetPaymentById(int id)
    {
        var payment = await _unitOfWork.PaymentRepository.GetByIdAsync(id);
        if (payment == null)
            return NotFound();

        return Ok(_mapper.Map<PaymentDto>(payment));
    }

    // معالجة الدفع باستخدام PayPal
    [HttpPost("process/{id}")]
    public async Task<IActionResult> ProcessPayment(int id)
    {
        var payment = await _unitOfWork.PaymentRepository.GetByIdAsync(id);
        if (payment == null)
            return NotFound();

        var order = await _unitOfWork.OrderRepo.GetByIdAsync(payment.OrderID);
        if (order == null)
            return NotFound("Order not found.");

        decimal totalAmount = order.TotalAmount;

        try
        {
            // إنشاء معاملة الدفع على PayPal
            var paymentUrl = await _payPalService.CreatePayPalPayment(totalAmount, "USD", "https://yourapp.com/success", "https://yourapp.com/cancel");

            // تحديث حالة الدفع إلى "Completed"
            payment.PaymentStatus = "Completed";
            _unitOfWork.PaymentRepository.UpdateAsync(payment);
            _unitOfWork.SaveAsync();

            // تسجيل المعاملة في قاعدة البيانات
            var transaction = new Transaction
            {
                Amount = totalAmount,
                TransactionDate = DateTime.UtcNow,
                OrderID = order.OrderID,
                PaymentID = payment.PaymentId,
                TransactionState = "Success" // تعيين حالة المعاملة
            };

            await _unitOfWork.TransactionRepository.InsertAsync(transaction);
            _unitOfWork.SaveAsync();

            return Ok(new { RedirectUrl = paymentUrl });
        }
        catch (Exception ex)
        {
            // في حالة فشل الدفع، يتم تسجيل المعاملة كـ "Failed"
            var failedTransaction = new Transaction
            {
                Amount = totalAmount,
                TransactionDate = DateTime.UtcNow,
                OrderID = order.OrderID,
                PaymentID = payment.PaymentId,
                TransactionState = "Failed" // تعيين حالة المعاملة
            };

            await _unitOfWork.TransactionRepository.InsertAsync(failedTransaction);
            _unitOfWork.SaveAsync();

            return StatusCode(500, new { message = "Payment processing failed", error = ex.Message });
        }
    }
}
