using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using project.DTOS.PaymentDto;
using project.Models;
using project.Services;
using project.UnitOfWorks;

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
        var order = await _unitOfWork.OrderRepository.GetByIdAsync(paymentDto.OrderID);
        if (order == null)
            return NotFound(new { message = "Order not found." });


        // إنشاء دفعة جديدة
        var payment = _mapper.Map<Payment>(paymentDto);
        payment.PaymentStatus = "Pending"; // تعيين حالة الدفع إلى "Pending"
        payment.PaymentDate = DateTime.UtcNow; // تعيين تاريخ الدفع
        payment.ApplicationUserId = order.ApplicationUserId; // تعيين CustomerID من الطلب

        await _unitOfWork.PaymentRepository.InsertAsync(payment);
        await _unitOfWork.SaveAsync(); // تأكد من استخدام SaveAsync هنا

        return Ok(_mapper.Map<PaymentDto>(payment)); // الرجوع بالدفعة
    }

    // جلب جميع المدفوعات
    [HttpGet]
    public async Task<IActionResult> GetPayments()
    {
        var payments = await _unitOfWork.PaymentRepository.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<PaymentDto>>(payments));
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePayment(int id, [FromBody] UpdatePaymentDto paymentDto)
    {
        if (id != paymentDto.PaymentId)
            return BadRequest(new { message = "Payment ID mismatch." });

        var payment = await _unitOfWork.PaymentRepository.GetPaymentByIdAsync(id);
        if (payment == null)
            return NotFound(new { message = "Payment not found." });

        // تحديث القيم
        payment.PaymentStatus = paymentDto.PaymentStatus ?? payment.PaymentStatus;
        payment.PaymentDate = paymentDto.PaymentDate ?? payment.PaymentDate;

        _unitOfWork.PaymentRepository.Update(payment);
        await _unitOfWork.SaveAsync();

        return Ok(_mapper.Map<PaymentDto>(payment));
    }
    // جلب دفعة حسب الـ ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetPaymentById(int id)
    {
        var payment = await _unitOfWork.PaymentRepository.GetPaymentByIdAsync(id);
        if (payment == null)
            return NotFound();

        return Ok(_mapper.Map<PaymentDto>(payment));
    }

    // معالجة الدفع باستخدام PayPal
    [HttpPost("process/{id}")]
    public async Task<IActionResult> ProcessPayment(int id)
    {
        var payment = await _unitOfWork.PaymentRepository.GetPaymentByIdAsync(id);
        if (payment == null)
            return NotFound();

        var order = await _unitOfWork.OrderRepository.GetByIdAsync(payment.OrderID);
        if (order == null)
            return NotFound("Order not found.");

        decimal totalAmount = order.TotalAmount;

        try
        {
            // إنشاء معاملة الدفع على PayPal
            var paymentUrl = await _payPalService.CreatePayPalPayment(totalAmount, "USD", "http://localhost:4200/thank-you", "https://yourapp.com/cancel");

            // تحديث حالة الدفع إلى "Completed"
            payment.PaymentStatus = "Completed";
            _unitOfWork.PaymentRepository.Update(payment);
            await _unitOfWork.SaveAsync(); // تأكد من استخدام SaveAsync هنا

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
            await _unitOfWork.SaveAsync(); // تأكد من استخدام SaveAsync هنا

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
            await _unitOfWork.SaveAsync(); // تأكد من استخدام SaveAsync هنا

            return StatusCode(500, new { message = "Payment processing failed", error = ex.Message });
        }
    }
    // جلب دفعة باستخدام OrderID
    [HttpGet("order/{orderId}")]
    public async Task<IActionResult> GetPaymentByOrderId(int orderId)
    {
        var payment = await _unitOfWork.PaymentRepository.GetPaymentByOrderIdAsync(orderId);
        if (payment == null)
            return NotFound(new { message = "No payment found for this order." });

        return Ok(_mapper.Map<PaymentDto>(payment));
    }


}
