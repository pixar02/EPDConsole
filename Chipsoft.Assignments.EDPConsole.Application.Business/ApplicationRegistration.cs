using Chipsoft.Assignments.EDPConsole.Application.Business.PipelineBehaviours;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Chipsoft.Assignments.EDPConsole.Application.Business;

public static class ApplicationRegistration
{
    public static void RegisterApplicationServices(this IServiceCollection services)
    {
        // FluentValidation
        services.AddValidatorsFromAssemblyContaining(typeof(ApplicationRegistration));

        // MediatR
        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssemblyContaining(typeof(ApplicationRegistration));
            // Pipeline
            configuration
                .AddOpenBehavior(typeof(ExceptionHandlingPipelineBehaviour<,>))
                .AddOpenBehavior(typeof(ValidationPipelineBehaviour<,>));
        });
    }
}