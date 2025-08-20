namespace PaymentWebApiService.Models
{
    public class PaymentDto
    {
        public int PaymentId { get; set; }
        public decimal TotalPayment { get; set; }
        public DateTime PaymentDate { get; set; }
        public int BookingId { get; set; }
    }
}
