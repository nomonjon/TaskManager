using FluentValidation;
using TaskManager.Application.DTOs;

namespace TaskManager.Application.Validators;

public class ProjectCreateValidator : AbstractValidator<CreateProjectDto>
{
    public ProjectCreateValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MinimumLength(3).WithMessage("Name cannot be less than 3 characters.")
            .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MinimumLength(6).WithMessage("Description cannot be less than 6 characters.")
            .MaximumLength(200).WithMessage("Description cannot exceed 200 characters.");
        
    }
}
