using Chipsoft.Assignments.EPDConsole.Domain;

namespace Chipsoft.Assignements.EDPConsole.Application.Contracts.Repositories;

public interface IDoctorRepository : IRepository<Doctor>
{
    public Task<IList<Doctor>> GetAllDoctors(CancellationToken cancellationToken);
}