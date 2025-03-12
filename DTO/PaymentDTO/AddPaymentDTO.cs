namespace project.DTO.PaymentDTO
{
    public class AddPaymentDTO
    {
        public string PaymentMethod { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime? PaymentDate { get; set; }
        public int? CustomerID { get; set; }
        public int? TransactionID { get; set; }
        public int? OrderID { get; set; }
    }
}
