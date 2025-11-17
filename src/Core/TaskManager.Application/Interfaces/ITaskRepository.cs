using TaskManager.Application.Common.Dto;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Interfaces;

public interface ITaskRepository : IRepository<TaskItem>
{
    Task<PagedResult<TaskItem>> GetPagedAsync(int page, int pageSize, string? sortField = null, string? sortOrder = "asc", string? search = null, CancellationToken cancellationToken = default);
}