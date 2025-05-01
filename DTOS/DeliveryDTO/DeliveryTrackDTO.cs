using project.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace project.DTOS.DeliveryDTO
{
    public class DeliveryTrackDTO
    {
        public int OrderID { get; set; }
        public DateTime? OrderDate { get; set; }
        public string ClientName { get; set; }
        public decimal TotalPrice { get; set; }
        public string? DeliveryId { get; set; }
        [StringLength(550)]
        public string? ClientMessege { get; set; }
        public int RequestType { get; set; }
    }
}
