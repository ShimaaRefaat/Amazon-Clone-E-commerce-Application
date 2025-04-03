namespace project.DTOS.PaymentDto
{
    public class CreatePaymentDto
    {
        public string PaymentMethod { get; set; }
        public int OrderID { get; set; }
        //public int CustomerID { get; set; } // إضافة CustomerID
    }

}
