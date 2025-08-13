using Chipsoft.Assignements.EDPConsole.Application.Contracts.Commands;

namespace Chipsoft.Assignments.EDPConsole.Application.Business.Validators;

using FluentValidation;

public class CreatePatientCommandValidator : AbstractValidator<CreatePatientCommand>
{
    public CreatePatientCommandValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(50).WithMessage("First name cannot exceed 50 characters.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(50).WithMessage("Last name cannot exceed 50 characters.");

        RuleFor(x => x.DateOfBirth)
            .NotEmpty().WithMessage("Date of birth is required.")
            .Must(dob => dob < DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("Date of birth must be in the past.");

        RuleFor(x => x.IDNumber)
            .NotEmpty().WithMessage("ID number is required.")
            .MaximumLength(20).WithMessage("ID number cannot exceed 20 characters.");

        RuleFor(x => x.BloodType)
            .IsInEnum().WithMessage("Invalid blood type.");

        RuleFor(x => x.Email)
            .EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email))
            .WithMessage("Invalid email address.");

        RuleFor(x => x.HouseNumber)
            .GreaterThan(0).When(x => x.HouseNumber.HasValue)
            .WithMessage("House number must be greater than 0.");

        RuleFor(x => x.Street)
            .MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.Street));

        RuleFor(x => x.City)
            .MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.City));
    }
}