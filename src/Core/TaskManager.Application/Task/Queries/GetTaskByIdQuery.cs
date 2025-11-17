using MediatR;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Task.Queries;

public class GetTaskByIdQuery : IRequest<TaskItem>
{
    public int Id { get; set; }
}

public class GetTaskByIdQueryHandler : IRequestHandler<GetTaskByIdQuery, TaskItem>
{
    private readonly ITaskRepository _repository;

    public GetTaskByIdQueryHandler(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<TaskItem> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
    {
        var res = await _repository.GetByIdAsync(request.Id, cancellationToken);
        return res;
    }
}