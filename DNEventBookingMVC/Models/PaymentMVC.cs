namespace DNEventBookingMVC.Models
{
    public class PaymentMVC
    {
        public int PaymentId { get; set; }
        public decimal TotalPayment { get; set; }
        public DateTime PaymentDate { get; set; }
        public int BookingId { get; set; }
    }
}
