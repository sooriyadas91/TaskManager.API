namespace TaskManager.Application.Interfaces;
public interface IUserRepository : IRepository<TaskManager.Domain.Entities.User>
{
    Task<TaskManager.Domain.Entities.User?> GetUserByNameAsync(string userName, CancellationToken cancellationToken = default);
}