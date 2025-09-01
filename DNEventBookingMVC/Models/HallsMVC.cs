using System.ComponentModel.DataAnnotations;

namespace DNEventBookingMVC.Models
{
    public class HallsMVC
    {
        public int HallId { get; set; }
        public string Address { get; set; }
        public string Branch { get; set; }
        public decimal ChargePerHour { get; set; }
        public string ContactNumber { get; set; }
        public string ImageUrl { get; set; }
        public bool IsAvailable { get; set; }

        // Add the missing BookingId property to resolve the error  
        public int BookingId { get; set; }
    }
}
