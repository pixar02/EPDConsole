using Chipsoft.Assignements.EDPConsole.Application.Contracts.Results;
using Chipsoft.Assignments.EPDConsole.Domain;
using MediatR;

namespace Chipsoft.Assignements.EDPConsole.Application.Contracts.Commands;

public class DeletePatientCommand : IRequest<Result<Patient>>
{
    public int Id { get; set; }

    public DeletePatientCommand(int id)
    {
        Id = id;
    }
}