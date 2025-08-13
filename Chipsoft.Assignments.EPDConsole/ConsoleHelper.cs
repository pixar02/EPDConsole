namespace Chipsoft.Assignments.EPDConsole;

public class ConsoleHelper
{
    public static string? Prompt(string message)
    {
        Console.Write(message);
        return Console.ReadLine();
    }

    public static string PromptRequired(string message)
    {
        string? input;
        do
        {
            Console.Write(message);
            input = Console.ReadLine();
        } while (string.IsNullOrWhiteSpace(input));

        return input.Trim();
    }

    public static void EndMessageWait(string message)
    {
        Console.Write(message);
        Console.ReadKey();
        Console.Clear();
    }
}