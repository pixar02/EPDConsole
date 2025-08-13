using Chipsoft.Assignements.EDPConsole.Application.Contracts.Repositories;
using Chipsoft.Assignments.EPDConsole.Infrastructure.DataAccess.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Chipsoft.Assignments.EPDConsole.Infrastructure.DataAccess;

public static class DataAccessRegistration
{
    public static void RegisterDataAccess(this IServiceCollection services)
    {
        services.AddDbContext<EPDDbContext>();

        services.AddScoped<IAppointmentRepository, AppointmentRepository>();
        services.AddScoped<IPatientRepository, PatientRepository>();
        services.AddScoped<IDoctorRepository, DoctorRepository>();
    }
}