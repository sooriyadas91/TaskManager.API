using AutoMapper;
using MediatR;
using TaskManager.Application.Common.Dto;
using TaskManager.Application.Interfaces;
using TaskManager.Application.Task.Dto;

namespace TaskManager.Application.Task.Queries;

public class SearchTasksQuery : IRequest<PagedResult<TaskItemDto>>
{
    public int Page { get; set; } = 0;
    public int PageSize { get; set; } = 10;
    public string? SortField { get; set; }
    public string? SortOrder { get; set; } = "asc";
    public string? Search { get; set; }
}

public class SearchTasksHandler : IRequestHandler<SearchTasksQuery, PagedResult<TaskItemDto>>
{
    private readonly ITaskRepository _repository;
    private readonly IMapper _mapper;

    public SearchTasksHandler(ITaskRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PagedResult<TaskItemDto>> Handle(SearchTasksQuery request, CancellationToken cancellationToken)
    {
        var paged = await _repository.GetPagedAsync(request.Page, request.PageSize, request.SortField, request.SortOrder, request.Search, cancellationToken);

        var dtoItems = _mapper.Map<IReadOnlyList<TaskItemDto>>(paged.Items);

        return new PagedResult<TaskItemDto>
        {
            Items = dtoItems,
            TotalCount = paged.TotalCount,
            Page = paged.Page,
            PageSize = paged.PageSize
        };
    }
}