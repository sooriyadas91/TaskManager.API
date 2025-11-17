using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Linq.Expressions;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Common;

namespace TaskManager.Infrastructure.Data
{
    public class RepositoryBase<T> : IRepository<T> where T : BaseEntity
    {
        private readonly AppDbContext _dbContext;

        public RepositoryBase(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async virtual Task<T> AddAsync(T t, CancellationToken cancellationToken = default)
        {
            await _dbContext.Set<T>().AddAsync(t, cancellationToken);
            return t;
        }

        public T Update(T t)
        {
            _dbContext.Set<T>().Update(t);
            return t;
        }

        public void Delete(T t)
        {
            t.Archived = true;
            _dbContext.Set<T>().Attach(t);
        }

        public async virtual Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default) => 
            await _dbContext.Set<T>().Where(t => t.Archived == false).ToListAsync(cancellationToken);

        public async Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Set<T>().FindAsync(id, cancellationToken);
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
