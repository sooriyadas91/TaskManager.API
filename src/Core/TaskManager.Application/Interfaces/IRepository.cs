using System.Linq.Expressions;

namespace TaskManager.Application.Interfaces
{
    public interface IRepository<T> where T : class
    {

        Task<T> AddAsync(T t, CancellationToken cancellationToken = default);
        T Update(T t);
        void Delete(T t);
        Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken);
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
