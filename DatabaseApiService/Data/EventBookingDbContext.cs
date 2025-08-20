
using DatabaseApiService.Models;
using Microsoft.EntityFrameworkCore;

namespace DatabaseApiService.Data
{
    public class EventBookingDbContext : DbContext
    {
        public EventBookingDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Halls> Halls { get; set; }



    }
}
