using Chipsoft.Assignements.EDPConsole.Application.Contracts.Commands;
using Chipsoft.Assignements.EDPConsole.Application.Contracts.Repositories;
using Chipsoft.Assignements.EDPConsole.Application.Contracts.Results;
using MediatR;

namespace Chipsoft.Assignments.EDPConsole.Application.Business.Commands.Patient;

public class CreatePatientCommandHandler : IRequestHandler<CreatePatientCommand, Result<EPDConsole.Domain.Patient>>
{
    
    private readonly IPatientRepository _patientRepository;

    public CreatePatientCommandHandler(IPatientRepository patientRepository)
    {
        _patientRepository = patientRepository;
    }

    public async Task<Result<EPDConsole.Domain.Patient>> Handle(CreatePatientCommand request,
        CancellationToken cancellationToken)
    {
        var patient = new EPDConsole.Domain.Patient
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            DateOfBirth = request.DateOfBirth,
            IDNumber = request.IDNumber,
            BloodType = request.BloodType,
            IsPositive = request.IsPositive,
            Email = request.Email,
            Street = request.Street,
            HouseNumber = request.HouseNumber,
            City = request.City
        };

        await _patientRepository.Create(patient, cancellationToken);

        return await Result<EPDConsole.Domain.Patient>.SuccessAsync(patient);
    }
}