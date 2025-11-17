using MediatR;
using TaskManager.Application.Common.Exceptions;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Task.Commands;

public class UpdateTaskCommand : IRequest<TaskItem?>
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public bool IsCompleted { get; set; }
    public string? Assignee { get; set; }
    public int StatusId { get; set; }
    public int PriorityId { get; set; }

}

public class UpdateTaskCommandHandler : IRequestHandler<UpdateTaskCommand, TaskItem?>
{
    private readonly ITaskRepository _repository;

    public UpdateTaskCommandHandler(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<TaskItem?> Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var existingTask = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (existingTask == null)
            {
                throw new NotFoundException($"Task with ID {request.Id} not found.");
            }
            existingTask.Title = request.Title;
            existingTask.Description = request.Description;
            existingTask.DueDate = request.DueDate;
            existingTask.IsCompleted = request.IsCompleted;
            existingTask.Assignee = request.Assignee;
            existingTask.StatusId = request.StatusId;
            existingTask.PriorityId = request.PriorityId;

            _repository.Update(existingTask);
            await _repository.SaveChangesAsync(cancellationToken);

            return existingTask;
        }
        catch (Exception ex)
        {
            throw new Exception($"An error occurred while creating the task. - {ex.Message}");
        }
    }
}