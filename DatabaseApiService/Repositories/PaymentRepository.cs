
using DatabaseApiService.Data;
using DatabaseApiService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DatabaseApiService.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        EventBookingDbContext db;
        public PaymentRepository(EventBookingDbContext ctx)
        {
            db=ctx;
        }
        public async Task<int> AddAsync(Payment entity)
        {
            await db.Payments.AddAsync(entity);
            return await db.SaveChangesAsync();
        }

        public Task DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Payment>> FindByNameAsync(string name)
        {
            throw new NotImplementedException();
        }
        
        public async Task<IEnumerable<Payment>> GetAllAsync()
        {
            return await db.Payments.ToListAsync();
            
        }


        public async Task<Payment> GetByIdAsync(int id)
        {
            return await db.Payments.FindAsync(id);
        }

        public Task<bool> UpdateAsync(int id, Payment modifiedEntity)
        {
            throw new NotImplementedException();
        }
    }
}
