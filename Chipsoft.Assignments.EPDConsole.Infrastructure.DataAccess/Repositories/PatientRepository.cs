using Chipsoft.Assignements.EDPConsole.Application.Contracts.Repositories;
using Chipsoft.Assignments.EPDConsole.Domain;
using Microsoft.EntityFrameworkCore;

namespace Chipsoft.Assignments.EPDConsole.Infrastructure.DataAccess.Repositories;

public class PatientRepository : Repository<Patient>, IPatientRepository
{
    public PatientRepository(EPDDbContext dbContext) : base(dbContext, dbContext.Set<Patient>())
    {
    }

    public async Task<IList<Patient>> GetAllPatients(CancellationToken cancellationToken)
    {
        return await DbSet.OrderBy(p => p.LastName)
            .ThenBy(p => p.FirstName).ToListAsync(cancellationToken);
    }
}