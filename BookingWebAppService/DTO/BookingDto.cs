using System.ComponentModel.DataAnnotations;

namespace BookingWebApiService.Models
{
    public class BookingDto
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
