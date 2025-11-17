using MediatR;
using Microsoft.AspNetCore.Identity;
using TaskManager.Application.Common.Exceptions;
using TaskManager.Application.Interfaces;

namespace TaskManager.Application.User.Queries;

public class LoginQuery : IRequest<LoginResult>
{
    public required string Username { get; set; }
    public required string Password { get; set; }
}

public class LoginQueryHandler : IRequestHandler<LoginQuery, LoginResult>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<Domain.Entities.User> _passwordHasher;

    public LoginQueryHandler(IUserRepository userRepository, IPasswordHasher<Domain.Entities.User> passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<LoginResult> Handle(LoginQuery request, CancellationToken cancellationToken)
    {

        var user = await _userRepository.GetUserByNameAsync(request.Username, cancellationToken);
        if (user == null || !user.IsActive)
            throw new NotFoundException("User not exist or not in active status");

        var verify = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verify == PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedAccessException("Invalid Username or Password");
        }

        return new LoginResult(user.Id, user.Username, user.FullName, user.IsActive);
    }
}

public sealed record LoginResult(int Id, string Username, string? FullName, bool IsActive);