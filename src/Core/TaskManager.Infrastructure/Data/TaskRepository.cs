using Microsoft.EntityFrameworkCore;
using TaskManager.Application.Common.Dto;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;

namespace TaskManager.Infrastructure.Data;

public class TaskRepository : RepositoryBase<TaskItem>, ITaskRepository
{
    private readonly AppDbContext _dbContext;
    public TaskRepository(AppDbContext dbContext) : base(dbContext)
    {
        _dbContext = dbContext;
    }

    public async override Task<IReadOnlyList<TaskItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Tasks.Where(t => t.Archived == false)
                    .Include(t => t.Status).Include(t => t.Priority).ToListAsync(cancellationToken);
    }

    public async Task<PagedResult<TaskItem>> GetPagedAsync(int page, int pageSize, string? sortField = null, string? sortOrder = "asc", string? search = null, CancellationToken cancellationToken = default)
    {
        if (page < 0) page = 0;
        if (pageSize <= 0) pageSize = 10;

        IQueryable<TaskItem> query = _dbContext.Tasks
            .AsNoTracking()
            .Where(t => t.Archived == false)
            .Include(t => t.Status)
            .Include(t => t.Priority);

        // Generic search across common text fields using extension
        query = query.ApplySearch(search, "Title", "Description", "Assignee", "Status.Name", "Priority.Name");

        // Generic sorting using extension (support nested properties)
        var descending = string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);
        query = query.ApplySorting(sortField, descending, defaultSort: "Created");

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip(page * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<TaskItem>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }
}