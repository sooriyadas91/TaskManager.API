using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Lookups.Queries;

namespace TaskManager.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class LookupsController : ControllerBase
{
    private readonly IMediator _mediator;

    public LookupsController(IMediator mediator) => _mediator = mediator;

    // GET: api/lookups/statuses
    [HttpGet("statuses")]
    public async Task<IActionResult> GetStatuses(CancellationToken cancellationToken)
    {
        var statuses = await _mediator.Send(new GetAllTaskStatusesQuery(), cancellationToken);
        return Ok(statuses);
    }

    // GET: api/lookups/priorities
    [HttpGet("priorities")]
    public async Task<IActionResult> GetPriorities(CancellationToken cancellationToken)
    {
        var priorities = await _mediator.Send(new GetAllPrioritiesQuery(), cancellationToken);
        return Ok(priorities);
    }
}