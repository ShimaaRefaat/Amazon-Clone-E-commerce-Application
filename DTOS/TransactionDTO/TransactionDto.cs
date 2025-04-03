namespace project.DTOS.TransactionDTO
{
    public class TransactionDto
    {
        public int TransactionId { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public int OrderID { get; set; }

    }
}
