using project.Interfaces;
using project.Models;
namespace project.Services
{
    public class RefundService : IRefundService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PayPalService _payPalService;

        public RefundService(IUnitOfWork unitOfWork, PayPalService payPalService)
        {
            _unitOfWork = unitOfWork;
            _payPalService = payPalService;
        }

        public async Task<(bool Success, string Message, decimal? RefundAmount)> ProcessRefundAsync(int orderId)
        {
            try
            {
                var order = await _unitOfWork.OrderRepository.GetByIdAsync(orderId);
                if (order == null)
                    return (false, "Order not found.", null);

                var payment = await _unitOfWork.PaymentRepository.GetPaymentByOrderIdAsync(orderId);
                if (payment == null)
                    return (false, "Payment not found for this order.", null);

                var transaction = await _unitOfWork.TransactionRepository.GetByOrderIdAsync(orderId);
                if (transaction == null)
                {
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
                    transaction.TransactionState = "Refunded";
                    transaction.TransactionDate = DateTime.UtcNow;
                    _unitOfWork.TransactionRepository.Update(transaction);
                }

                if (payment.PaymentMethod == "PayPal" && !string.IsNullOrEmpty(payment.PayPalPaymentId))
                {
                    var saleId = transaction.PayPalSaleId;
                    if (string.IsNullOrEmpty(saleId))
                    {
                        var paymentDetails = await _payPalService.GetPaymentDetails(payment.PayPalPaymentId);
                        saleId = paymentDetails.transactions[0].related_resources[0].sale.id.ToString();
                        transaction.PayPalSaleId = saleId;
                    }

                    var refundResult = await _payPalService.ProcessRefund(saleId, order.TotalAmount, "USD");
                    if (!refundResult)
                        return (false, "PayPal refund failed.", null);
                }

                payment.PaymentStatus = "Refunded";
                _unitOfWork.PaymentRepository.Update(payment);

                foreach (var item in order.OrderItems)
                {
                    if (item.Product != null && item.Quantity.HasValue)
                    {
                        item.Product.StockQuantity += item.Quantity.Value;
                        await _unitOfWork.ProductRepository.UpdateAsync(item.Product);
                    }
                }

                await _unitOfWork.SaveAsync();
                return (true, "Refund processed successfully.", order.TotalAmount);
            }
            catch (Exception ex)
            {
                return (false, $"Refund processing failed: {ex.Message}", null);
            }
        }
    }

}
