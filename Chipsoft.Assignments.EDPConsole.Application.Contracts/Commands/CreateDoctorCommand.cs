using Chipsoft.Assignements.EDPConsole.Application.Contracts.Results;
using Chipsoft.Assignments.EPDConsole.Domain;
using Chipsoft.Assignments.EPDConsole.Enum;
using MediatR;

namespace Chipsoft.Assignements.EDPConsole.Application.Contracts.Commands;

public class CreateDoctorCommand : IRequest<Result<Doctor>>
{
    public string Name { get; set; }
    public Gender Gender { get; set; }
}