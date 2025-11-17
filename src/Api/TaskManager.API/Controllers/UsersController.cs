using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using TaskManager.Application.User.Commands;
using TaskManager.Application.Common.Exceptions;

namespace TaskManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserCommand request, CancellationToken cancellationToken = default)
    {
        if (request is null)
            throw new ValidationException(new Dictionary<string, string[]>
            {
                { "Request", new[] { "Request body is required." } }
            });

        var id = await _mediator.Send(request, cancellationToken);
        return Ok(id);
    }
}