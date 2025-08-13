using Chipsoft.Assignements.EDPConsole.Application.Contracts.Commands;
using FluentValidation;

namespace Chipsoft.Assignments.EDPConsole.Application.Business.Validators;

public class DeleteDoctorCommandValidator : AbstractValidator<DeleteDoctorCommand>
{
    public DeleteDoctorCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Id must be greater than 0.");
    }
}