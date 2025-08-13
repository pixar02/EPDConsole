using Chipsoft.Assignements.EDPConsole.Application.Contracts.Commands;
using FluentValidation;

namespace Chipsoft.Assignments.EDPConsole.Application.Business.Validators;

public class CreateDoctorCommandValidator : AbstractValidator<CreateDoctorCommand>
{
    public CreateDoctorCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.");

        RuleFor(x => x.Gender)
            .IsInEnum().WithMessage("Gender must be a valid value.");
    }
}