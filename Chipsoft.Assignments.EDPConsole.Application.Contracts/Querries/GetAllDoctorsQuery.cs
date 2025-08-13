using Chipsoft.Assignements.EDPConsole.Application.Contracts.Results;
using Chipsoft.Assignments.EPDConsole.Domain;
using MediatR;

namespace Chipsoft.Assignements.EDPConsole.Application.Contracts.Querries;

public class GetAllDoctorsQuery : IRequest<Result<IEnumerable<Doctor>>>
{
    
}