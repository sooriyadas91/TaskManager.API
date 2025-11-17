using AutoMapper;
using MediatR;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Task.Commands;

public class CreateTaskCommand : IRequest<TaskItem>
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public string? Assignee { get; set; }
    public int StatusId { get; set; }
    public int PriorityId { get; set; }
}

public class CreateTaskHandler : IRequestHandler<CreateTaskCommand, TaskItem>
{
    private readonly ITaskRepository _repository;
    private readonly IMapper _mapper;

    public CreateTaskHandler(ITaskRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<TaskItem> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var entity = _mapper.Map<TaskItem>(request);

            await _repository.AddAsync(entity, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return entity;
        }
        catch (Exception ex)
        {
            throw new Exception($"An error occurred while creating the task. - {ex.Message}");
        }
    }
}