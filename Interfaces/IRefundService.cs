namespace project.Interfaces
{
    public interface IRefundService
    {
      
            Task<(bool Success, string Message, decimal? RefundAmount)> ProcessRefundAsync(int orderId);
        

    }
}
