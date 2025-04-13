namespace project.DTOS.ReviewsDTOS
{
    public class ReadReviewsDTO
    {
        public decimal? Rating { get; set; }
        public string ReviewText { get; set; }
        public DateTime? ReviewDate { get; set; }
        public string UserName { get; set; } // ← الاسم الجديد الصحيح
    }
}
