namespace project.DTO.PaymentDTO
{
    public class UpdatePaymentDTO
    {
        public int PaymentId { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime? PaymentDate { get; set; }
    }
}
