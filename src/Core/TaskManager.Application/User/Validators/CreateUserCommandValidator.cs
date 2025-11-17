using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Application.Task.Commands;
using TaskManager.Application.User.Commands;

namespace TaskManager.Application.User.Validators
{
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserCommandValidator()
        {
            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("Username is required.")
                .MaximumLength(100).WithMessage("Username must be at most 100 characters.");
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters.")
                .MaximumLength(100).WithMessage("Password must be at most 100 characters.");
            RuleFor(x => x.FullName)
                .MaximumLength(200).WithMessage("Full Name must be at most 200 characters.")
                .When(x => !string.IsNullOrWhiteSpace(x.FullName));
        }
    }
}
