using project.Models;

namespace project.Interfaces
{
    public interface IPaymentRepository : IGenericRepository<Payment>
    {
        Task<Payment> CreatePaymentAsync(Payment payment);
        Task<IEnumerable<Payment>> GetPaymentsAsync();
        Task<Payment> GetPaymentByIdAsync(int id);
        Task<bool> ProcessPaymentAsync(Payment payment);
        Task InsertAsync(Payment payment);
        Task Update(Payment payment);
        Task<Payment?> GetPaymentByOrderIdAsync(int orderId);


        Task<Payment> GetPaymentByPayPalIdAsync(string payPalPaymentId);
        Task<Payment> GetPaymentByPayPalToken(string token);
        Task<Payment> GetPaymentByPayPalId(string payPalPaymentId);
        Task Save();


    }

}
