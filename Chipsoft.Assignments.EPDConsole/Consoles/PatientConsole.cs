using Chipsoft.Assignements.EDPConsole.Application.Contracts.Commands;
using Chipsoft.Assignements.EDPConsole.Application.Contracts.Querries;
using Chipsoft.Assignments.EPDConsole.Enum;
using MediatR;

namespace Chipsoft.Assignments.EPDConsole.Consoles;

public class PatientConsole : BaseConsole
{
    public PatientConsole(IMediator mediator) : base(mediator)
    {
    }

    public async Task AddPatient()
    {
        Console.WriteLine("\n=== Add Patient ===");
        var command = new CreatePatientCommand
        {
            FirstName = ConsoleHelper.PromptRequired("Enter first name: "),
            LastName = ConsoleHelper.PromptRequired("Enter last name: "),
            IDNumber = ConsoleHelper.PromptRequired("Enter ID number: "),
            Email = ConsoleHelper.Prompt("Enter email address: "),
            Street = ConsoleHelper.Prompt("Enter street: "),
            City = ConsoleHelper.Prompt("Enter city: ")
        };

        // House number
        var houseInput = ConsoleHelper.Prompt("Enter house number: ");
        if (!string.IsNullOrEmpty(houseInput))
        {
            if (!int.TryParse(houseInput, out var houseNumber))
            {
                ConsoleHelper.EndMessageWait("Invalid house number. Aborting...");
                return;
            }

            command.HouseNumber = houseNumber;
        }

        // Date of birth
        var dobInput = ConsoleHelper.PromptRequired("Enter date of birth (yyyy-MM-dd): ");
        if (!DateOnly.TryParse(dobInput, out var dob))
        {
            ConsoleHelper.EndMessageWait("Invalid date format. Aborting...");
            return;
        }

        command.DateOfBirth = dob;
        
        // Blood type
        var bloodTypeInput = ConsoleHelper.PromptRequired("Enter blood type (A, B, AB, O): ").ToUpper();
        if (!System.Enum.TryParse<BloodType>(bloodTypeInput, true, out var bloodType))
        {
            ConsoleHelper.EndMessageWait("Invalid blood type. Aborting...");
            return;
        }

        command.BloodType = bloodType;

        // Rh factor
        var rhInput = ConsoleHelper.PromptRequired("Is the blood type positive? (y/n/blank for unknown): ").Trim()
            .ToLower();
        command.IsPositive = rhInput switch
        {
            "y" => true,
            "n" => false,
            _ => null
        };


        var result = await _mediator.Send(command);
        ConsoleHelper.EndMessageWait(result is { Succeeded: true } ? "Patient added successfully." : "Failed to add patient");
    }


    public async Task DeletePatient()
    {
        Console.WriteLine("\n=== Delete Patient ===");

        // Step 1: Get all patients
        var result = await _mediator.Send(new GetAllPatientsQuery());

        if (result.Succeeded && !result.Data.Any())
        {
            ConsoleHelper.EndMessageWait("No patients found.");
            return;
        }

        // Step 2: Display list
        Console.WriteLine("\nAvailable Patients:");
        foreach (var patient in result.Data)
        {
            Console.WriteLine(
                $"ID: {patient.Id} | Name: {patient.FirstName} {patient.LastName} | Gender: {patient.Gender}");
        }

        // Step 3: Prompt for ID
        var idInput = ConsoleHelper.PromptRequired("\nEnter patient ID to delete: ");
        if (!int.TryParse(idInput, out var patientId))
        {
            ConsoleHelper.EndMessageWait("Invalid ID format. Please try again.");
            return;
        }

        // Step 4: Delete
        await _mediator.Send(new DeletePatientCommand(patientId));

        ConsoleHelper.EndMessageWait($"Patient with ID {patientId} deleted (if found).");
    }
}