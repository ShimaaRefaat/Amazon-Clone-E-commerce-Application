namespace project.DTO.PaymentDTO
{
    public class GetPaymentDTO
    {
        public int PaymentId { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime? PaymentDate { get; set; }

        public int? CustomerID { get; set; }
        public string CustomerName { get; set; } 

        public int? TransactionID { get; set; }
        public int? OrderID { get; set; }
    }
}
