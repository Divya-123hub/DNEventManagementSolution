
using DatabaseApiService.Models;

namespace DatabaseApiService.Repositories
{
    public interface IRepository<T>
    {

        Task<T> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> FindByNameAsync(string name);
        Task<bool> UpdateAsync(int id, T modifiedEntity);
        Task DeleteAsync(int id);
        Task<int> AddAsync(T entity);
    }

    public interface IHallRepository : IRepository<Halls> { }
    public interface IUserRepository : IRepository<User> { }
    public interface IBookingRepository : IRepository<Booking> { }
    public interface IPaymentRepository : IRepository<Payment> { }
}
