using Chipsoft.Assignements.EDPConsole.Application.Contracts.Commands;
using FluentValidation;

namespace Chipsoft.Assignments.EDPConsole.Application.Business.Validators;

public class DeletePatientCommandValidator : AbstractValidator<DeleteDoctorCommand>
{
    public DeletePatientCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Id must be greater than 0.");
    }
}