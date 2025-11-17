using MediatR;
using Microsoft.AspNetCore.Identity;
using TaskManager.Application.Interfaces;
namespace TaskManager.Application.User.Commands;

public class CreateUserCommand : IRequest<int>
{
    public required string UserName { get; set; }
    public required string Password { get; set; }
    public string FullName { get; set; }
    public bool IsActive { get; set; }
}


public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand,int>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<TaskManager.Domain.Entities.User> _passwordHasher;

    public CreateUserCommandHandler(IUserRepository userRepository, IPasswordHasher<TaskManager.Domain.Entities.User> passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<int> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {

        var existing = await _userRepository.GetUserByNameAsync(request.UserName, cancellationToken);
        if (existing is not null)
            throw new InvalidOperationException("Username already exists.");

        var user = new TaskManager.Domain.Entities.User
        {
            Username = request.UserName.Trim(),
            FullName = request.FullName?.Trim(),
            IsActive = request.IsActive
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        var added = await _userRepository.AddAsync(user, cancellationToken);
        await _userRepository.SaveChangesAsync(cancellationToken);

        return added.Id;
    }
}

