using Chipsoft.Assignements.EDPConsole.Application.Contracts.Results;
using Chipsoft.Assignments.EPDConsole.Domain;
using MediatR;

namespace Chipsoft.Assignements.EDPConsole.Application.Contracts.Querries;

public record GetAllPatientsQuery : IRequest<Result<IEnumerable<Patient>>>;