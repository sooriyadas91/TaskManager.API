using AutoMapper;
using MediatR;
using TaskManager.Application.Interfaces;
using TaskManager.Application.Task.Dto;

namespace TaskManager.Application.Task.Queries;

public class GetAllTasksQuery : IRequest<IReadOnlyList<TaskItemDto>>
{
    public string? OwnerUsername { get; set; }
    public string? Filter { get; set; }
    public string? SortBy { get; set; }
    public bool Descending { get; set; }

}

public class GetAllTasksHandler : IRequestHandler<GetAllTasksQuery, IReadOnlyList<TaskItemDto>>
{
    private readonly ITaskRepository _repository;
    private readonly IMapper _mapper;

    public GetAllTasksHandler(ITaskRepository repository , IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<TaskItemDto>> Handle(GetAllTasksQuery request, CancellationToken cancellationToken)
    {

        var list = await _repository.GetAllAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<TaskItemDto>>(list);
    }
}