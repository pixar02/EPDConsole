using Chipsoft.Assignments.EPDConsole.Domain;

namespace Chipsoft.Assignements.EDPConsole.Application.Contracts.Repositories;

public interface IAppointmentRepository : IRepository<Appointment>
{
    public Task<List<Appointment>> GetAllAppointments(CancellationToken cancellationToken);
}