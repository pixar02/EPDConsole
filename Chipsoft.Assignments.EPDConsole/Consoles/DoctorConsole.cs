using Chipsoft.Assignements.EDPConsole.Application.Contracts.Commands;
using Chipsoft.Assignements.EDPConsole.Application.Contracts.Querries;
using Chipsoft.Assignments.EPDConsole.Enum;
using MediatR;

namespace Chipsoft.Assignments.EPDConsole.Consoles;

public class DoctorConsole : BaseConsole
{
    public DoctorConsole(IMediator mediator) : base(mediator)
    {
    }

    public async Task AddPhysician()
    {
        Console.WriteLine("\n=== Add Physician ===");
        var command = new CreateDoctorCommand
        {
            Name = ConsoleHelper.PromptRequired("Enter physician name: ")
        };

        var genderInput = ConsoleHelper.PromptRequired("Enter gender (Male/Female): ");

        if (!System.Enum.TryParse(genderInput, true, out Gender gender))
        {
            ConsoleHelper.EndMessageWait("Invalid gender. Please try again.");
            return;
        }

        command.Gender = gender;

        var result = await _mediator.Send(command);

        ConsoleHelper.EndMessageWait(result is { Succeeded: true }
            ? "Physician added successfully."
            : "Failed to add Physician");
    }

    public async Task DeletePhysician()
    {
        Console.WriteLine("\n=== Delete Physician ===");

        // Step 1: Get all doctors
        var result = await _mediator.Send(new GetAllDoctorsQuery());

        if (result.Succeeded && !result.Data.Any())
        {
            ConsoleHelper.EndMessageWait("No physicians found.");
            return;
        }

        // Step 2: Display list
        Console.WriteLine("\nAvailable Physicians:");
        foreach (var doctor in result.Data)
        {
            Console.WriteLine($"ID: {doctor.Id} | Name: {doctor.Name} | Gender: {doctor.Gender}");
        }

        // Step 3: Prompt for ID
        var idInput = ConsoleHelper.PromptRequired("\nEnter physician ID to delete: ");
        if (!int.TryParse(idInput, out var doctorId))
        {
            ConsoleHelper.EndMessageWait("Invalid ID format. Please try again.");
            return;
        }

        // Step 4: Delete
        await _mediator.Send(new DeleteDoctorCommand(doctorId));

        ConsoleHelper.EndMessageWait($"Physician with ID {doctorId} deleted (if found).");
    }
}