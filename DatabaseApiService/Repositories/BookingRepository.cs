
using DatabaseApiService.Data;
using DatabaseApiService.Models;
using DatabaseApiService.Repositories;
using Microsoft.EntityFrameworkCore;

namespace DatabaseApiService.Repository
{
    public class BookingRepository : IBookingRepository
    {
        private readonly EventBookingDbContext db;

        public BookingRepository(EventBookingDbContext ctx)
        {
            db = ctx;
        }

        public async Task<int> AddAsync(Booking entity)
        {
           
            await db.Bookings.AddAsync(entity);
            return await db.SaveChangesAsync();
        }


        public async Task DeleteAsync(int id)
        {
            var booking = await db.Bookings.FindAsync(id);
            if (booking != null)
            {
                db.Bookings.Remove(booking);
                await db.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Booking>> FindByNameAsync(string name)
        {
            return await db.Bookings
                .Where(b => b.EventType.Contains(name))
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetAllAsync()
        {
            return await db.Bookings.ToListAsync();
        }

        public async Task<Booking> GetByIdAsync(int id)
        {
            return await db.Bookings.FindAsync(id);
        }

    public async Task<bool> UpdateAsync(int id, Booking modifiedEntity)
{
    var existing = await db.Bookings.FindAsync(id);
    if (existing == null)
        return false;

    // update properties
    existing.UserId = modifiedEntity.UserId;
    existing.HallId = modifiedEntity.HallId;
    existing.EventType = modifiedEntity.EventType;
    existing.Duration = modifiedEntity.Duration;
    existing.MaxPeople = modifiedEntity.MaxPeople;
    existing.BookingDate = modifiedEntity.BookingDate;

    db.Bookings.Update(existing);
    await db.SaveChangesAsync();
    return true;
}

    }
}
