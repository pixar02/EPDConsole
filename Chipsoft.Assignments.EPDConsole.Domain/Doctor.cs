using Chipsoft.Assignments.EPDConsole.Enum;

namespace Chipsoft.Assignments.EPDConsole.Domain;

public class Doctor
{
    public int Id { get; set; }

    public string Name { get; set; }
    public Gender Gender { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}