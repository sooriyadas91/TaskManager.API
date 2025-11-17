using MediatR;

namespace TaskManager.Application.Features.Users.CreateUser;

public sealed record CreateUserCommand(string Username, string Password, string? FullName = null, bool IsActive = true) : IRequest<int>;