using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace DatabaseApiService.Models
{
    public class Halls
    {
       
        [Key]
        public int HallId { get; set; }
        public string Address { get; set; }
        public string Branch { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ChargePerHour { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }
        public string ImageUrl { get; set; }
        public string ContactNumber { get; set; }
          
       
    }
}
