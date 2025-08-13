using Chipsoft.Assignements.EDPConsole.Application.Contracts.Commands;
using Chipsoft.Assignements.EDPConsole.Application.Contracts.Repositories;
using Chipsoft.Assignements.EDPConsole.Application.Contracts.Results;
using Chipsoft.Assignments.EPDConsole.Enum;
using MediatR;

namespace Chipsoft.Assignments.EDPConsole.Application.Business.Commands.Doctor;

public class DeleteDoctorCommandHandler : IRequestHandler<DeleteDoctorCommand, Result<EPDConsole.Domain.Doctor>>
{
    private readonly IDoctorRepository _repository;

    public DeleteDoctorCommandHandler(IDoctorRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<EPDConsole.Domain.Doctor>> Handle(DeleteDoctorCommand request,
        CancellationToken cancellationToken)
    {
        var doctor = await _repository.FindById(request.Id, cancellationToken);

        if (doctor is null)
        {
            return await Result<EPDConsole.Domain.Doctor>.FailedAsync("Doctor does not exist.", Reason.NotFound);
        }

        await _repository.Delete(doctor, cancellationToken);

        return await Result<EPDConsole.Domain.Doctor>.SuccessAsync(doctor);
    }
}