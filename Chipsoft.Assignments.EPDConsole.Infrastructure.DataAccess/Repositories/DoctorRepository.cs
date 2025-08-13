using Chipsoft.Assignements.EDPConsole.Application.Contracts.Repositories;
using Chipsoft.Assignments.EPDConsole.Domain;
using Microsoft.EntityFrameworkCore;

namespace Chipsoft.Assignments.EPDConsole.Infrastructure.DataAccess.Repositories;

public class DoctorRepository : Repository<Doctor>, IDoctorRepository
{
    public DoctorRepository(EPDDbContext dbContext) : base(dbContext, dbContext.Set<Doctor>())
    {
    }

    public async Task<IList<Doctor>> GetAllDoctors(CancellationToken cancellationToken)
    {
        return await DbSet.OrderBy(d => d.Name).ToListAsync(cancellationToken);
    }
}