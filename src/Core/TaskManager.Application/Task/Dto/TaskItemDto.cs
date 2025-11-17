namespace TaskManager.Application.Task.Dto
{
    public class TaskItemDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? DueDate { get; set; }
        public string? Assignee { get; set; }
        public int StatusId { get; set; }
        public int PriorityId { get; set; }
        public string? Status { get; set; }
        public string? Priority { get; set; }
    }
}
