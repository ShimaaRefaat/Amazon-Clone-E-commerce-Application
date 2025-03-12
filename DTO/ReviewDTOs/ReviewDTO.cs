using System;

namespace project.DTO.ReviewDTOs
{
    public class ReviewDTO
    {
        public decimal? Rating { get; set; }
        public string ReviewText { get; set; }
        public DateTime? ReviewDate { get; set; }
        public int ProductID { get; set; }
        public int CustomerID { get; set; }
    }
}
