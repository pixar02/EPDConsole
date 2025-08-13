using Chipsoft.Assignements.EDPConsole.Application.Contracts.Querries;
using Chipsoft.Assignements.EDPConsole.Application.Contracts.Repositories;
using Chipsoft.Assignements.EDPConsole.Application.Contracts.Results;
using MediatR;

namespace Chipsoft.Assignments.EDPConsole.Application.Business.Queries.Appointment;

public class GetAllAppointmentsQueryHandler : IRequestHandler<GetAllAppointmentsQuery,
    Result<IEnumerable<EPDConsole.Domain.Appointment>>>
{
    private readonly IAppointmentRepository _repository;

    public GetAllAppointmentsQueryHandler(IAppointmentRepository appointmentRepository)
    {
        _repository = appointmentRepository;
    }


    public async Task<Result<IEnumerable<EPDConsole.Domain.Appointment>>> Handle(GetAllAppointmentsQuery request,
        CancellationToken cancellationToken)
    {
        var appointments = await _repository.GetAllAppointments(cancellationToken);

        return await Result<IEnumerable<EPDConsole.Domain.Appointment>>.SuccessAsync(appointments);
    }
}