using Chipsoft.Assignements.EDPConsole.Application.Contracts.Commands;
using FluentValidation;

namespace Chipsoft.Assignments.EDPConsole.Application.Business.Validators;

public class CreateAppointmentCommandValidator : AbstractValidator<CreateAppointmentCommand>
{
    public CreateAppointmentCommandValidator()
    {
        RuleFor(x => x.PatientId)
            .GreaterThan(0).WithMessage("PatientId must be greater than 0.");

        RuleFor(x => x.DoctorId)
            .GreaterThan(0).WithMessage("DoctorId must be greater than 0.");

        RuleFor(x => x.AppointmentDate)
            .GreaterThan(DateTime.Now.AddMinutes(-1)).WithMessage("Appointment date must be in the future.");
    }
}