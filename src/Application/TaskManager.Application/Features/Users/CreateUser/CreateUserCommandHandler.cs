using MediatR;
using Microsoft.AspNetCore.Identity;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Features.Users.CreateUser;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, int>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;

    public CreateUserCommandHandler(IUserRepository userRepository, IPasswordHasher<User> passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<int> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // Basic validation
        if (string.IsNullOrWhiteSpace(request.Username))
            throw new ArgumentException("Username is required", nameof(request.Username));
        if (string.IsNullOrWhiteSpace(request.Password))
            throw new ArgumentException("Password is required", nameof(request.Password));

        var existing = await _userRepository.GetUserByNameAsync(request.Username, cancellationToken);
        if (existing is not null)
            throw new InvalidOperationException("Username already exists.");

        var user = new User
        {
            Username = request.Username.Trim(),
            FullName = request.FullName?.Trim(),
            IsActive = request.IsActive
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        var added = await _userRepository.AddAsync(user, cancellationToken);
        await _userRepository.SaveChangesAsync(cancellationToken);

        return added.Id;
    }
}