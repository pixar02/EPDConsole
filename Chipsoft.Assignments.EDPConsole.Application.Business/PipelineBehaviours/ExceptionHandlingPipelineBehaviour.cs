using Chipsoft.Assignements.EDPConsole.Application.Contracts.Results;
using Chipsoft.Assignments.EPDConsole.Enum;
using MediatR;

namespace Chipsoft.Assignments.EDPConsole.Application.Business.PipelineBehaviours;

public sealed class ExceptionHandlingPipelineBehaviour<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse> where TResponse : Result, new()
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        try
        {
            return await next(cancellationToken);
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Exception caught while handling {typeof(TRequest).Name} with request data: {request}");

            return new TResponse
            {
                Succeeded = false, Messages = new[] { new Message(exception.Message, Reason.Unhandled) }
            };
        }
    }
}