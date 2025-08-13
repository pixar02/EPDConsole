using Chipsoft.Assignments.EPDConsole.Consoles;
using Microsoft.Extensions.DependencyInjection;

namespace Chipsoft.Assignments.EPDConsole;

public static class ConsoleRegistration
{
    public static void RegisterConsoleApplication(this IServiceCollection services)
    {
        services.AddScoped<PatientConsole>();
        services.AddScoped<AppointmentConsole>();
        services.AddScoped<PatientConsole>();
    }
}