using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Common.Exceptions;
using TaskManager.Application.User.Queries;

namespace TaskManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }


    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginQuery request, CancellationToken cancellationToken = default)
    {
        if (request is null)
            throw new ValidationException(new Dictionary<string, string[]>
            {
                { "Request", new[] { "Request body is required." } }
            });

        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            throw new ValidationException(new Dictionary<string, string[]>
            {
                { "Credentials", new[] { "Username and Password are required." } }
            });

        var result = await _mediator.Send(request, cancellationToken);
        if (result is null)
            throw new UnauthorizedAccessException("Invalid credentials.");

        return Ok(result);
    }
}