namespace TaskManager.Domain.Common;

public abstract class BaseEntity
{
    public int Id { get; set; }
    public bool Archived { get; set; }
}
