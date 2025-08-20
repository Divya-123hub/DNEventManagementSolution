
using DatabaseApiService.Data;
using DatabaseApiService.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace DatabaseApiService.Repositories
{
    public class HallRepository : IHallRepository
    {
        EventBookingDbContext db = null;
        public HallRepository(EventBookingDbContext ctx)
        {
         db = ctx;   
        }
        public async Task<int> AddAsync(Halls entity)
        {
           await db.Halls.AddAsync(entity);
            await db.SaveChangesAsync();
            return entity.HallId;
        }

        public async Task DeleteAsync(int id)
        {
            var hall = await db.Halls.FindAsync(id);
            if (hall != null)
            {
                db.Halls.Remove(hall);
                await db.SaveChangesAsync();
            }
        }

        public Task<IEnumerable<Halls>> FindByNameAsync(string name)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Halls>> GetAllAsync()
        {
            return await db.Halls.ToListAsync();
        }

        public async  Task<Halls> GetByIdAsync(int id)
        {
            return await db.Halls.FindAsync(id);
             
        }

        public async Task<bool> UpdateAsync(int id, Halls modifiedEntity)
        {
            var hall = await db.Halls.FindAsync(id);
            if (hall == null)
            {
                return false;
            }
            hall.Address = modifiedEntity.Address;
            hall.Branch = modifiedEntity.Branch;
            hall.ChargePerHour = modifiedEntity.ChargePerHour;
            hall.IsAvailable = modifiedEntity.IsAvailable;

            await db.SaveChangesAsync();
            return true;
        }
    }
}
