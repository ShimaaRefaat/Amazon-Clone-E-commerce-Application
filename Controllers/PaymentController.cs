using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using project.DTOS.PaymentDto;
using project.Models;
using project.Services;
using project.UnitOfWorks;
using System.Linq;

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
        // 1. التحقق من وجود الطلب
        var order = await _unitOfWork.OrderRepository.GetByIdAsync(paymentDto.OrderID);
        if (order == null)
            return NotFound(new { message = "Order not found." });

        // 2. التحقق من عدم وجود دفعة سابقة لهذا الطلب
        var existingPayment = await _unitOfWork.PaymentRepository.GetPaymentByOrderIdAsync(paymentDto.OrderID);
        if (existingPayment != null)
        {
            return Conflict(new
            {
                message = "Payment already exists for this order.",
                existingPaymentId = existingPayment.PaymentId,
                //existingPaymentStatus = existingPayment.PaymentStatus
            });
        }

        // 3. إنشاء الدفعة الجديدة
        var payment = _mapper.Map<Payment>(paymentDto);
        //payment.PaymentStatus = null;
        payment.PaymentDate = DateTime.UtcNow;
        payment.ApplicationUserId = order.ApplicationUserId;

        await _unitOfWork.PaymentRepository.InsertAsync(payment);
        await _unitOfWork.SaveAsync();

        return Ok(_mapper.Map<PaymentDto>(payment));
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

        //payment.PaymentStatus = paymentDto.PaymentStatus ?? payment.PaymentStatus;
        payment.PaymentDate = paymentDto.PaymentDate ?? payment.PaymentDate;
        payment.PaymentMethod = paymentDto.PaymentMethod ?? payment.PaymentMethod;

        _unitOfWork.PaymentRepository.Update(payment);
        await _unitOfWork.SaveAsync();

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

        try
        {
            var result = await _payPalService.CreatePayPalPayment(
                order.TotalAmount,
                "USD",
                $"http://localhost:4200/thankyou?paymentId={payment.PaymentId}",
                "http://localhost:4200/payment-canceled");

            payment.PayPalToken = result.Token;
            payment.PayPalPaymentId = result.PaymentId;
            _unitOfWork.PaymentRepository.Update(payment);
            await _unitOfWork.SaveAsync();




            return Ok(new { RedirectUrl = result.ApprovalUrl });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }


        


    }

    [HttpGet("confirm")]
    public async Task<IActionResult> ConfirmPayment(
    [FromQuery] string paymentId,
    [FromQuery] string token,
    [FromQuery] string PayerID)
    {
        try
        {
            if (string.IsNullOrEmpty(paymentId) || string.IsNullOrEmpty(token) || string.IsNullOrEmpty(PayerID))
                return BadRequest(new { message = "Missing required parameters." });

            // 1. تنفيذ الدفع في PayPal
            var executionResult = await _payPalService.ExecutePayment(paymentId, PayerID);
            if (!executionResult.IsSuccess)
                return BadRequest(new { message = "Payment execution failed.", error = executionResult.ErrorMessage });

            // 2. جلب تفاصيل الدفع
            var paymentDetails = await _payPalService.GetPaymentDetails(paymentId);
            if (paymentDetails.state.ToString().ToLower() != "approved")
                return BadRequest(new { message = "Payment not approved after execution." });

            // 3. البحث عن الدفع في قاعدة البيانات
            var payment = await _unitOfWork.PaymentRepository.GetPaymentByPayPalToken(token);
            if (payment == null)
                return NotFound(new { message = "Payment not found in our system." });

            // 4. جلب الطلب المرتبط
            var order = await _unitOfWork.OrderRepository.GetByIdAsync(payment.OrderID);
            if (order == null)
                return NotFound(new { message = "Order not found." });

            // 5. التحقق من تطابق المبالغ
            var transactionAmount = decimal.Parse(paymentDetails.transactions[0].amount.total.ToString());
            if (order.TotalAmount != transactionAmount)
                return BadRequest(new { message = "Payment amount does not match order amount." });

            // 6. تحديث الدفع
            payment.PayPalPaymentId = paymentId;
            payment.PaymentStatus = "Completed";
            payment.PaymentMethod = "PayPal";
            _unitOfWork.PaymentRepository.Update(payment);

            // 7. تحديث أو إنشاء سجل المعاملة
            var transaction = await _unitOfWork.TransactionRepository.GetByPayPalPaymentIdAsync(paymentId);
            var saleId = paymentDetails.transactions[0].related_resources[0].sale.id.ToString();

            if (transaction == null)
            {
                transaction = new Transaction
                {
                    PaymentID = payment.PaymentId,
                    OrderID = payment.OrderID,
                    PayPalPaymentId = paymentId,
                    TransactionState = "Success",
                    PayPalSaleId = saleId,
                    TransactionDate = DateTime.UtcNow,
                    Amount = transactionAmount
                };

                await _unitOfWork.TransactionRepository.InsertAsync(transaction);
            }
            else
            {
                transaction.TransactionState = "Success";
                transaction.PayPalSaleId = saleId;
                transaction.TransactionDate = DateTime.UtcNow;
                _unitOfWork.TransactionRepository.Update(transaction);
            }

            await _unitOfWork.SaveAsync();

            return Ok(new
            {
                message = "Payment verified and completed successfully.",
                paymentId = payment.PaymentId,
                paypalPaymentId = paymentId,
                amount = order.TotalAmount
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "Payment verification failed",
                error = ex.Message,
                stackTrace = ex.StackTrace
            });
        }
    }


    [HttpPost("refund/{paymentId}")]
    public async Task<IActionResult> RefundPayment(string paymentId)
    {
        try
        {
            var transaction = await _unitOfWork.TransactionRepository.GetByPayPalPaymentIdAsync(paymentId);
            if (transaction == null)
                return NotFound(new { message = "Transaction not found." });

            // الحصول على تفاصيل البيع من PayPal
            var saleId = transaction.PayPalSaleId;
            var refundResult = await _payPalService.ProcessRefund(saleId, transaction.Amount.Value, "USD");
            if (!refundResult)
                return BadRequest(new { message = "Refund failed." });

            var payment = await _unitOfWork.PaymentRepository.GetByIdAsync(transaction.PaymentID);
            if (payment == null)
                return NotFound(new { message = "Payment not found." });

            payment.PaymentStatus = "Refunded";
            _unitOfWork.PaymentRepository.Update(payment);

            transaction.TransactionState = "Refunded";
            _unitOfWork.TransactionRepository.Update(transaction);

            var order = await _unitOfWork.OrderRepository.GetByIdAsync(payment.OrderID);
            if (order != null)
            {
                foreach (var item in order.OrderItems)
                {
                    if (item.Product != null && item.Quantity.HasValue)
                    {
                        item.Product.StockQuantity += item.Quantity.Value;
                        _unitOfWork.ProductRepository.UpdateAsync(item.Product);
                    }
                }
            }

            await _unitOfWork.SaveAsync();

            return Ok(new
            {
                message = "Refund processed successfully.",
                refundAmount = transaction.Amount,
                currency = "USD"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "Refund processing failed",
                error = ex.Message,
                stackTrace = ex.StackTrace
            });
        }
    }

    [HttpPost("refund/order/{orderId}")]
    public async Task<IActionResult> RefundByOrderId(int orderId)
    {
        try
        {
            // 1. Get the order
            var order = await _unitOfWork.OrderRepository.GetByIdAsync(orderId);
            if (order == null)
                return NotFound(new { message = "Order not found." });

            // 2. Get the payment associated with this order
            var payment = await _unitOfWork.PaymentRepository.GetPaymentByOrderIdAsync(orderId);
            if (payment == null)
                return NotFound(new { message = "Payment not found for this order." });

            // 3. Get the transaction (create if doesn't exist)
            var transaction = await _unitOfWork.TransactionRepository.GetByOrderIdAsync(orderId);
            if (transaction == null)
            {
                // Create new transaction if one doesn't exist
                transaction = new Transaction
                {
                    PaymentID = payment.PaymentId,
                    OrderID = orderId,
                    PayPalPaymentId = payment.PayPalPaymentId,
                    TransactionState = "Refunded",
                    TransactionDate = DateTime.UtcNow,
                    Amount = order.TotalAmount
                };
                await _unitOfWork.TransactionRepository.InsertAsync(transaction);
            }
            else
            {
                // Update existing transaction
                transaction.TransactionState = "Refunded";
                transaction.TransactionDate = DateTime.UtcNow;
                _unitOfWork.TransactionRepository.Update(transaction);
            }

            // 4. Process refund with PayPal if payment was via PayPal
            if (payment.PaymentMethod == "PayPal" && !string.IsNullOrEmpty(payment.PayPalPaymentId))
            {
                var saleId = transaction.PayPalSaleId;
                if (string.IsNullOrEmpty(saleId))
                {
                    // If we don't have a saleId, try to get it from PayPal
                    var paymentDetails = await _payPalService.GetPaymentDetails(payment.PayPalPaymentId);
                    saleId = paymentDetails.transactions[0].related_resources[0].sale.id.ToString();
                    transaction.PayPalSaleId = saleId;
                }

                var refundResult = await _payPalService.ProcessRefund(saleId, order.TotalAmount, "USD");
                if (!refundResult)
                    return BadRequest(new { message = "PayPal refund failed." });
            }

            // 5. Update payment status
            payment.PaymentStatus = "Refunded";
            _unitOfWork.PaymentRepository.Update(payment);

            // 6. Restore product stock quantities
            foreach (var item in order.OrderItems)
            {
                if (item.Product != null && item.Quantity.HasValue)
                {
                    item.Product.StockQuantity += item.Quantity.Value;
                    _unitOfWork.ProductRepository.UpdateAsync(item.Product);
                }
            }

            await _unitOfWork.SaveAsync();

            return Ok(new
            {
                message = "Refund processed successfully.",
                orderId,
                refundAmount = order.TotalAmount,
                currency = "USD"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "Refund processing failed",
                error = ex.Message
            });
        }
    }


    [HttpGet("order/{orderId}")]
    public async Task<IActionResult> GetPaymentByOrderId(int orderId)
    {
        var payment = await _unitOfWork.PaymentRepository.GetPaymentByOrderIdAsync(orderId);
        if (payment == null)
            return NotFound(new { message = "No payment found for this order." });

        return Ok(_mapper.Map<PaymentDto>(payment));
    }
}