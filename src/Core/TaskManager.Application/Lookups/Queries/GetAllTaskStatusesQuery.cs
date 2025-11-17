using MediatR;
using TaskManager.Application.Interfaces;
using TaskStatus = TaskManager.Domain.Entities.TaskStatus;

namespace TaskManager.Application.Lookups.Queries;

public class GetAllTaskStatusesQuery : IRequest<IReadOnlyList<TaskStatus>>
{
}

public class GetAllTaskStatusesQueryHandler : IRequestHandler<GetAllTaskStatusesQuery, IReadOnlyList<TaskStatus>>
{
    private readonly IRepository<TaskStatus> _statusRepository;

    public GetAllTaskStatusesQueryHandler(IRepository<TaskStatus> statusRepository)
    {
        _statusRepository = statusRepository;
    }

    public async Task<IReadOnlyList<TaskStatus>> Handle(GetAllTaskStatusesQuery request, CancellationToken cancellationToken)
    {
        var list = await _statusRepository.GetAllAsync(cancellationToken);
        return list;
    }
}