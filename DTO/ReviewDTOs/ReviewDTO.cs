using System;

namespace project.DTO.ReviewDTOs
{
    public class ReviewDTO
    {
        public decimal Rating { get; set; } // تأكد من أن التقييم مطلوب
        public string ReviewText { get; set; }
        public DateTime ReviewDate { get; set; } = DateTime.UtcNow; // تعيين التاريخ تلقائيًا
        public int ProductID { get; set; }
        public string ApplicationUserId { get; set; } // استبدال CustomerID بـ ApplicationUserId


     
    }
}
