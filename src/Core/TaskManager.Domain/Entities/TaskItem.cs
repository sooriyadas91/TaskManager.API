using TaskManager.Domain.Common;

namespace TaskManager.Domain.Entities;

public class TaskItem : BaseAuditableEntity
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime? DueDate { get; set; }

    // New: assignee and lookup references
    public string? Assignee { get; set; }

    // Status FK + navigation
    public int StatusId { get; set; }
    public TaskStatus? Status { get; set; }

    // Priority FK + navigation
    public int PriorityId { get; set; }
    public Priority? Priority { get; set; }
}