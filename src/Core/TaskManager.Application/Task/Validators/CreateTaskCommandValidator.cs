using FluentValidation;
using TaskManager.Application.Task.Commands;

namespace TaskManager.Application.Task.Validators;

public class CreateTaskCommandValidator : AbstractValidator<CreateTaskCommand>
{
    public CreateTaskCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(250).WithMessage("Title must be at most 250 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Description must be at most 2000 characters.")
            .When(x => x.Description != null);

        RuleFor(x => x.Assignee)
            .MaximumLength(100).WithMessage("Assignee must be at most 100 characters.")
            .When(x => x.Assignee != null);

        RuleFor(x => x.DueDate)
            .Must(d => d == null || d.Value >= DateTime.UtcNow.Date)
            .WithMessage("DueDate cannot be in the past.")
            .When(x => x.DueDate != null);

        RuleFor(x => x.StatusId)
           .NotEmpty().WithMessage("Status is required.");

        RuleFor(x => x.PriorityId)
           .NotEmpty().WithMessage("Priority is required.");
    }
}