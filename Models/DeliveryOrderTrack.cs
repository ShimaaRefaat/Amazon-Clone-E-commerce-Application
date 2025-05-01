using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace project.Models
{
    public class DeliveryOrderTrack
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderTrackId { get; set; }
        // Get Order Id From Table Orders
        public int OrderID { get; set; }
        [ForeignKey("OrderID")]
        public virtual Order Order { get; set; }
        // Get User Id From Table ApplicationUser
        public string ? DeliveryId { get; set; }
        [ForeignKey("DeliveryId")]
        public virtual ApplicationUser User { get; set; }


          [StringLength(550)]
  public string? ClientMessege {get; set; }


        public int RequestType { get; set; } = 0;
    }

}
