using MediatR;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Lookups.Queries;

public class GetAllPrioritiesQuery : IRequest<IReadOnlyList<Priority>>
{
}

public class GetAllPrioritiesQueryHandler : IRequestHandler<GetAllPrioritiesQuery, IReadOnlyList<Priority>>
{
    private readonly IRepository<Priority> _priorityRepository;

    public GetAllPrioritiesQueryHandler(IRepository<Priority> priorityRepository)
    {
        _priorityRepository = priorityRepository;
    }

    public async Task<IReadOnlyList<Priority>> Handle(GetAllPrioritiesQuery request, CancellationToken cancellationToken)
    {
        var list = await _priorityRepository.GetAllAsync(cancellationToken);
        return list;
    }
}