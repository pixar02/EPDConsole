using Chipsoft.Assignements.EDPConsole.Application.Contracts.Repositories;
using Chipsoft.Assignments.EPDConsole.Domain;
using Microsoft.EntityFrameworkCore;

namespace Chipsoft.Assignments.EPDConsole.Infrastructure.DataAccess.Repositories;

public class AppointmentRepository : Repository<Appointment>, IAppointmentRepository

{
    public AppointmentRepository(EPDDbContext dbContext) : base(dbContext, dbContext.Set<Appointment>())
    {
    }

    public Task<List<Appointment>> GetAllAppointments(CancellationToken cancellationToken)
    {
        return DbSet.OrderBy(a => a.Doctor.Name)
            .ThenBy(a => a.DateTime)
            .ToListAsync(cancellationToken);
    }
}