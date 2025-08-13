using Chipsoft.Assignments.EPDConsole.Domain;

namespace Chipsoft.Assignements.EDPConsole.Application.Contracts.Repositories;

public interface IPatientRepository : IRepository<Patient>
{
    Task<IList<Patient>> GetAllPatients(CancellationToken cancellationToken);
}