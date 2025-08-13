using Chipsoft.Assignements.EDPConsole.Application.Contracts.Results;
using Chipsoft.Assignments.EPDConsole.Enum;
using FluentValidation;
using MediatR;

namespace Chipsoft.Assignments.EDPConsole.Application.Business.PipelineBehaviours;

public sealed class ValidationPipelineBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse> where TResponse : Result, new()
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationPipelineBehaviour(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any()) return await next(cancellationToken);

        var failureMessages = _validators
            .Select(validator => validator.Validate(request))
            .SelectMany(result => result.Errors)
            .Where(failure => failure is not null)
            .Select(failure => new Message(failure.ErrorMessage, Reason.NotValid, failure.PropertyName))
            .ToList();

        if (failureMessages.Count == 0) return await next(cancellationToken);

        failureMessages.ForEach(Console.WriteLine);
        return new TResponse { Succeeded = false, Messages = failureMessages };
    }
}