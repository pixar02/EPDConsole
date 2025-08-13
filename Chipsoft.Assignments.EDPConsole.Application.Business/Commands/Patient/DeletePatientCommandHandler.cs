using Chipsoft.Assignements.EDPConsole.Application.Contracts.Commands;
using Chipsoft.Assignements.EDPConsole.Application.Contracts.Repositories;
using Chipsoft.Assignements.EDPConsole.Application.Contracts.Results;
using Chipsoft.Assignments.EPDConsole.Enum;
using MediatR;

namespace Chipsoft.Assignments.EDPConsole.Application.Business.Commands.Patient;

public class DeletePatientCommandHandler : IRequestHandler<DeletePatientCommand, Result<EPDConsole.Domain.Patient>>
{
    private readonly IPatientRepository _repository;

    public DeletePatientCommandHandler(IPatientRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<EPDConsole.Domain.Patient>> Handle(DeletePatientCommand request,
        CancellationToken cancellationToken)
    {
        var patient = await _repository.FindById(request.Id, cancellationToken);

        if (patient is null)
        {
            return await Result<EPDConsole.Domain.Patient>.FailedAsync("Patient does not exist.", Reason.NotFound);
        }

        await _repository.Delete(patient, cancellationToken);

        return await Result<EPDConsole.Domain.Patient>.SuccessAsync(patient);
    }
}