using Chipsoft.Assignements.EDPConsole.Application.Contracts.Querries;
using Chipsoft.Assignements.EDPConsole.Application.Contracts.Repositories;
using Chipsoft.Assignements.EDPConsole.Application.Contracts.Results;
using MediatR;

namespace Chipsoft.Assignments.EDPConsole.Application.Business.Queries.Doctor;

public class
    GetAllDoctorsCommandHandler : IRequestHandler<GetAllDoctorsQuery, Result<IEnumerable<EPDConsole.Domain.Doctor>>>
{
    private readonly IDoctorRepository _doctorRepository;

    public GetAllDoctorsCommandHandler(IDoctorRepository doctorRepository)
    {
        _doctorRepository = doctorRepository;
    }

    public async Task<Result<IEnumerable<EPDConsole.Domain.Doctor>>> Handle(GetAllDoctorsQuery request,
        CancellationToken cancellationToken)
    {
        var docs = await _doctorRepository.GetAllDoctors(cancellationToken);
        return await Result<IEnumerable<EPDConsole.Domain.Doctor>>.SuccessAsync(docs);
    }
}