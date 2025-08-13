using Chipsoft.Assignements.EDPConsole.Application.Contracts.Commands;
using Chipsoft.Assignements.EDPConsole.Application.Contracts.Querries;
using MediatR;

namespace Chipsoft.Assignments.EPDConsole.Consoles;

public class AppointmentConsole : BaseConsole
{
    public AppointmentConsole(IMediator mediator) : base(mediator)
    {
    }


    public async Task ShowAppointment()
    {
        Console.WriteLine("\n=== Appointments ===");

        var result = await _mediator.Send(new GetAllAppointmentsQuery());

        if (result.Succeeded && !result.Data.Any())
        {
            ConsoleHelper.EndMessageWait("No appointments found.");
            return;
        }

        foreach (var appt in result.Data)
        {
            Console.WriteLine(
                $"Doctor: {appt.Doctor.Name} | Patient: {appt.Patient.FirstName} {appt.Patient.LastName} | Date: {appt.DateTime:yyyy-MM-dd HH:mm}");
        }
    }

    public async Task AddAppointment()
    {
        Console.WriteLine("\n=== Add Appointment ===");

        // Step 1: Select Doctor
        var dResult = await _mediator.Send(new GetAllDoctorsQuery());
        if (dResult.Succeeded && !dResult.Data.Any())
        {
            ConsoleHelper.EndMessageWait("No doctors available. Cannot create appointment.");
            return;
        }

        Console.WriteLine("\nAvailable Doctors:");
        foreach (var d in dResult.Data)
        {
            Console.WriteLine($"ID: {d.Id} | Name: {d.Name} | Gender: {d.Gender}");
        }

        var doctorIdInput = ConsoleHelper.PromptRequired("\nEnter doctor ID: ");
        if (!int.TryParse(doctorIdInput, out var doctorId))
        {
            ConsoleHelper.EndMessageWait("Invalid doctor ID format.");
            return;
        }

        var selectedDoctor = dResult.Data.FirstOrDefault(d => d.Id == doctorId);
        if (selectedDoctor == null)
        {
            ConsoleHelper.EndMessageWait("Doctor not found.");
            return;
        }

        // Step 2: Select Patient
        var pResult = await _mediator.Send(new GetAllPatientsQuery());
        if (pResult.Succeeded && !pResult.Data.Any())
        {
            ConsoleHelper.EndMessageWait("No patients available. Cannot create appointment.");
            return;
        }

        Console.WriteLine("\nAvailable Patients:");
        foreach (var p in pResult.Data)
        {
            Console.WriteLine($"ID: {p.Id} | Name: {p.FirstName} {p.LastName}");
        }

        var patientIdInput = ConsoleHelper.PromptRequired("\nEnter patient ID: ");
        if (!int.TryParse(patientIdInput, out var patientId))
        {
            ConsoleHelper.EndMessageWait("Invalid patient ID format.");
            return;
        }

        var selectedPatient = pResult.Data.FirstOrDefault(p => p.Id == patientId);
        if (selectedPatient == null)
        {
            ConsoleHelper.EndMessageWait("Patient not found.");
            return;
        }

        // Step 3: Enter Appointment Date
        var dateInput = ConsoleHelper.PromptRequired("Enter appointment date (yyyy-MM-dd HH:mm): ");
        if (!DateTime.TryParse(dateInput, out var appointmentDate))
        {
            ConsoleHelper.EndMessageWait("Invalid date/time format.");
            return;
        }

        await _mediator.Send(new CreateAppointmentCommand(patientId, doctorId, appointmentDate));

        ConsoleHelper.EndMessageWait(
            $"✅ Appointment added: {selectedDoctor.Name} with {selectedPatient.FirstName} {selectedPatient.LastName} on {appointmentDate:yyyy-MM-dd HH:mm}");
    }
}