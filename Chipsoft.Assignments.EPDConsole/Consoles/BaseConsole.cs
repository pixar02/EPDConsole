using MediatR;

namespace Chipsoft.Assignments.EPDConsole.Consoles;

public abstract class BaseConsole
{
    protected readonly IMediator _mediator;

    public BaseConsole(IMediator mediator)
    {
        _mediator = mediator;
    }
}