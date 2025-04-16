namespace project.DTOS.PaymentDto
{
    public class PaymentDto
    {
        public int PaymentId { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime? PaymentDate { get; set; }
        public int OrderID { get; set; }
    }

    public class UpdatePaymentDto
    {
        public int PaymentId { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string PaymentMethod { get; set; } // ✅ أضفناها هنا

    }
}
