using System.ComponentModel.DataAnnotations;

namespace DNEventBookingMVC.Models
{
    public class HallsMVC
    {
        [Key]
        public int HallId { get; set; }
        [Required]
        public string Address { get; set; }
        [Required]
        public string Branch { get; set; }
        [Required]
        public string ChargePerHour { get; set; }
        [Required]
        public string ContactNumber { get; set; }
        public string ImageUrl { get; set; }
        public bool IsAvailable { get; set; }

    }
}
