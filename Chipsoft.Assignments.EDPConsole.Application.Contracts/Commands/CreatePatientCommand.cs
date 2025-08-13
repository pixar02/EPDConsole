using Chipsoft.Assignements.EDPConsole.Application.Contracts.Results;
using Chipsoft.Assignments.EPDConsole.Domain;
using Chipsoft.Assignments.EPDConsole.Enum;
using MediatR;

namespace Chipsoft.Assignements.EDPConsole.Application.Contracts.Commands;

public record CreatePatientCommand : IRequest<Result<Patient>>
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public string IDNumber { get; set; }

    public BloodType BloodType { get; set; }
    public bool? IsPositive { get; set; } = null;

    public string? Email { get; set; }

    public string? Street { get; set; }
    public int? HouseNumber { get; set; }
    public string? City { get; set; }
}