using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DatabaseApiService.Models
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }

        [Required]
        public int UserId { get; set; }  

        [Required]
        public int HallId { get; set; }  

        [Required]
        public string EventType { get; set; }

        [Required]
        public int Duration { get; set; } 

        [Required]
        public int MaxPeople { get; set; }

        [Required]
        public DateTime BookingDate { get; set; }

        
    }
}
