namespace HallWebApiService.Models
{
    public class Halls
    {
        public int HallId { get; set; }
        public string Address { get; set; }
        public string Branch { get; set; }
        public decimal ChargePerHour { get; set; }
        public decimal Price { get; set; }
        public string ContactNumber { get; set; }

        public string ImageUrl { get; set; }
        public bool IsAvailable { get; set; }
    }
}
