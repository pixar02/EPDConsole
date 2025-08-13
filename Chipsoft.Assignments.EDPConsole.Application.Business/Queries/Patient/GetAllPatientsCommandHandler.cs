using Chipsoft.Assignements.EDPConsole.Application.Contracts.Querries;
using Chipsoft.Assignements.EDPConsole.Application.Contracts.Repositories;
using Chipsoft.Assignements.EDPConsole.Application.Contracts.Results;
using MediatR;

namespace Chipsoft.Assignments.EDPConsole.Application.Business.Queries.Patient;

public class
    GetAllPatientsCommandHandler : IRequestHandler<GetAllPatientsQuery, Result<IEnumerable<EPDConsole.Domain.Patient>>>
{
    private readonly IPatientRepository _patientRepository;

    public GetAllPatientsCommandHandler(IPatientRepository patientRepository)
    {
        _patientRepository = patientRepository;
    }

    public async Task<Result<IEnumerable<EPDConsole.Domain.Patient>>> Handle(GetAllPatientsQuery request,
        CancellationToken cancellationToken)
    {
        var patients = await _patientRepository.GetAllPatients(cancellationToken);
        return await Result<IEnumerable<EPDConsole.Domain.Patient>>.SuccessAsync(patients);
    }
}