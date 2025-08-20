using DatabaseApiService.Data;
using DatabaseApiService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DatabaseApiService.Repositories
{
    public class UserRepository : IUserRepository
    {
        EventBookingDbContext db = null;
        public UserRepository(EventBookingDbContext ctx)
        {
            db = ctx;
        }
        public async Task<int> AddAsync(User entity)
        {
            await db.Users.AddAsync(entity);
            return await db.SaveChangesAsync();
        }

        public Task DeleteAsync(int id)
        {
            var e = db.Users.Find(id);
            db.Users.Remove(e);
            db.SaveChanges();
           return Task.CompletedTask;
        }

        public Task<IEnumerable<User>> FindByNameAsync(string name)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await db.Users.ToListAsync();    
        }

        public async Task<User> GetByIdAsync(int id)
        {
            return await db.Users.FindAsync(id);
        }

        public async Task<bool> UpdateAsync(int id, User modifiedEntity)
        {
            var user = await db.Users.FindAsync(id);
            if (user == null)
            {
                return false;
            }
            user.UserId= modifiedEntity.UserId;
            user.UserName = modifiedEntity.UserName;
            user.UserEmail = modifiedEntity.UserEmail;
            user.Address = modifiedEntity.Address;
            user.Gender= modifiedEntity.Gender;

            await db.SaveChangesAsync();
            return true;
        }
    }
}
