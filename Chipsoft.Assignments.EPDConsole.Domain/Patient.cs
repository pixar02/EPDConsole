using Chipsoft.Assignments.EPDConsole.Enum;

namespace Chipsoft.Assignments.EPDConsole.Domain;

public class Patient
{
    public int Id { get; set; }

    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public string IDNumber { get; set; }
    public Gender Gender { get; set; }

    public BloodType BloodType { get; set; }
    public bool? IsPositive { get; set; } = null;

    public string? Email { get; set; }

    public string? Street { get; set; }
    public int? HouseNumber { get; set; }
    public string? City { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}