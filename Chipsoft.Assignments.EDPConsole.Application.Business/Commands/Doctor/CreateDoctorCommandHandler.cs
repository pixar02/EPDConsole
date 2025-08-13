using Chipsoft.Assignements.EDPConsole.Application.Contracts.Commands;
using Chipsoft.Assignements.EDPConsole.Application.Contracts.Repositories;
using Chipsoft.Assignements.EDPConsole.Application.Contracts.Results;
using MediatR;

namespace Chipsoft.Assignments.EDPConsole.Application.Business.Commands.Doctor;

public class CreateDoctorCommandHandler : IRequestHandler<CreateDoctorCommand, Result<EPDConsole.Domain.Doctor>>
{
    private readonly IDoctorRepository _doctorRepository;

    public CreateDoctorCommandHandler(IDoctorRepository doctorRepository)
    {
        _doctorRepository = doctorRepository;
    }

    public async Task<Result<EPDConsole.Domain.Doctor>> Handle(CreateDoctorCommand request,
        CancellationToken cancellationToken)
    {
        var doc = new EPDConsole.Domain.Doctor
        {
            Name = request.Name,
            Gender = request.Gender
        };
        
        await _doctorRepository.Create(doc, cancellationToken);

        return await Result<EPDConsole.Domain.Doctor>.SuccessAsync(doc);
    }
}