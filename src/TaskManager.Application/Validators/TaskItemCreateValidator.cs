using FluentValidation;
using TaskManager.Application.DTOs;

namespace TaskManager.Application.Validators;

public class TaskItemCreateValidator : AbstractValidator<CreateTaskItemDto>
{
    public TaskItemCreateValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MinimumLength(3).WithMessage("Title cannot be less than 3 characters.")
            .MaximumLength(100).WithMessage("Title cannot exceed 100 characters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MinimumLength(6).WithMessage("Description cannot be less than 6 characters.")
            .MaximumLength(200).WithMessage("Description cannot exceed 200 characters.");
        
        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid task status value.");
    }
}
