using System.ComponentModel.DataAnnotations;

namespace DNEventBookingMVC.Models
{
    public class BookingMVC
    {
        public int BookingId { get; set; }
        public int UserId { get; set; }
        public int HallId { get; set; }
        [Required]
        public string EventType { get; set; }
        public int Duration { get; set; }
        public int MaxPeople { get; set; }
        public DateTime BookingDate { get; set; }
    }
}
