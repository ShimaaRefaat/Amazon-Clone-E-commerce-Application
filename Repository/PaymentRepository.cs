using project.Models;

namespace project.Repository
{
    public class PaymentRepository : GenericRepository<Payment>
    {
        public PaymentRepository(AmazonCloneDBContext _amazon) : base(_amazon)
        {
        }

        public Payment GetById(int id)
        {
            return amazon.Payments.FirstOrDefault(n => n.PaymentId == id);
        }
    }
}
