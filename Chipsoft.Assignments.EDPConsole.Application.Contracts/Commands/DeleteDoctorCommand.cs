using Chipsoft.Assignements.EDPConsole.Application.Contracts.Results;
using Chipsoft.Assignments.EPDConsole.Domain;
using MediatR;

namespace Chipsoft.Assignements.EDPConsole.Application.Contracts.Commands;

public class DeleteDoctorCommand : IRequest<Result<Doctor>>
{
    public int Id { get; set; }

    public DeleteDoctorCommand(int id)
    {
        Id = id;
    }
}