using ConsoleUserInputSamplesApp.Classes.Core;
using ConsoleUserInputSamplesApp.Models;
using SpectreConsoleInputsLibrary;
using Spectre.Console;

namespace ConsoleUserInputSamplesApp.Classes;

internal class Samples
{
    /// <summary>
    /// Creates and returns a <see cref="Person"/> object by prompting the user for input.
    /// </summary>
    /// <returns>
    /// A <see cref="Person"/> object containing the user's input for first name, last name, gender, and birth date.
    /// </returns>
    /// <remarks>
    /// This method clears the console, displays a pink-colored message using <see cref="SpectreConsoleHelpers.PrintPink"/>, 
    /// and collects user input for the <see cref="Person"/> properties using methods from <see cref="Prompts"/>.
    /// </remarks>
    public static Person GetPerson()
    {
        Console.Clear();

        SpectreConsoleHelpers.PrintPink();
        SpectreConsoleHelpers.InfoPill(Justify.Left,"Enter the following.");
        SpectreConsoleHelpers.EmptyLine();
            
        var firstName = Prompts.GetFirstName(false);
        var lastName = Prompts.GetLastName(false);
        var gender = Prompts.GetGender();
        var birthDate = Prompts.GetDateOnly();

        var person = new Person
        {
            Id = 1,
            FirstName = firstName,
            LastName = lastName,
            Gender = gender,
            BirthDate = birthDate
        };

        return person;
    }
    public static void ViewPerson(Person person)
    {
        Console.Clear();
            
        SpectreConsoleHelpers.PrintPink();
        SpectreConsoleHelpers.InfoPill(Justify.Left, "Person Details");
        SpectreConsoleHelpers.EmptyLine();
            
        AnsiConsole.MarkupLine($"[bold yellow]ID:[/] {person.Id}");
        AnsiConsole.MarkupLine($"[bold yellow]First Name:[/] {person.FirstName}");
        AnsiConsole.MarkupLine($"[bold yellow]Last Name:[/] {person.LastName}");
        AnsiConsole.MarkupLine($"[bold yellow]Gender:[/] {person.Gender}");
        AnsiConsole.MarkupLine($"[bold yellow]Birth Date:[/] {person.BirthDate:yyyy-MM-dd}");
    }
    
    public static void ViewPersonList(List<Person> persons)
    {
        Console.Clear();

        SpectreConsoleHelpers.PrintPink();
        SpectreConsoleHelpers.InfoPill(Justify.Left, "Person List");
        SpectreConsoleHelpers.EmptyLine();

        var table = new Table();
        table.AddColumn("ID");
        table.AddColumn("First Name");
        table.AddColumn("Last Name");
        table.AddColumn("Gender");
        table.AddColumn("Birth Date");
        foreach (var person in persons)
        {
            table.AddRow(person.Id.ToString(), person.FirstName, person.LastName, person.Gender, person.BirthDate.ToString("yyyy-MM-dd"));
        }
        AnsiConsole.Write(table);
    }
}