namespace Chipsoft.Assignments.EPDConsole.Domain;

public class Appointment
{
    public int Id { get; set; }
    public Doctor Doctor { get; set; }
    public Patient Patient { get; set; }

    public DateTime DateTime { get; set; }

    public Appointment(Doctor doctor, Patient patient, DateTime dateTime)
    {
        Doctor = doctor;
        Patient = patient;
        DateTime = dateTime;
    }
}