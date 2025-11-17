using Microsoft.EntityFrameworkCore;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;

namespace TaskManager.Infrastructure.Data;

public class UserRepository : RepositoryBase<User>, IUserRepository
{
    private readonly AppDbContext _dbContext;
    public UserRepository(AppDbContext dbContext) : base(dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<User?> GetUserByNameAsync(string userName, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Users
            .Where(u => u.Username.Contains(userName) && !u.Archived).FirstOrDefaultAsync(cancellationToken);

    }
}