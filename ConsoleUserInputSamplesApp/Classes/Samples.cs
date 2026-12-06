using ConsoleUserInputSamplesApp.Classes.Core;
using ConsoleUserInputSamplesApp.Models;
using ConsoleUserInputSamplesApp.Validators;
using FluentValidation.Results;
using Spectre.Console;
using SpectreConsoleInputsLibrary;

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

    public static void ValidatePerson()
    {
        var people = MockedData.People();

        var person = people[4];

        var validator = new PersonValidator();
        var result = validator.Validate(person);
        
    }

    public static void PrintValidPerson(int index, Person person)
    {
        var table = new Table().Border(TableBorder.Rounded)
            .AddColumn("[bold yellow]Index[/]")
            .AddColumn("[bold green]First Name[/]")
            .AddColumn("[bold green]Last Name[/]")
            .AddColumn("[bold cyan]Birth Date[/]");

        table.AddRow($"[yellow]{index}[/]", $"[green]{person.FirstName.ConsoleEscape()}[/]",
            $"[green]{person.LastName.ConsoleEscape()}[/]", $"[cyan]{person.BirthDate:yyyy-MM-dd}[/]");

        AnsiConsole.Write(table);
    }

    public static void PrintValidationErrors(int index, List<ValidationFailure> resultErrors)
    {
        var table = new Table().Border(TableBorder.Rounded)
            .AddColumn(new TableColumn($"[red]Validation Errors for Person at Index {index}[/]").Centered())
            .AddColumn(new TableColumn("[yellow]Error Message[/]").Centered());

        foreach (var error in resultErrors) table.AddRow($"[bold]{error.PropertyName}[/]", error.ErrorMessage.ConsoleEscape());

        AnsiConsole.Write(table);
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
    
    public static void ViewPersonList()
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
        
        var people = MockedData.People();

        foreach (var person in people)
        {
            
            table.AddRow(
                person.Id.ToString(), 
                person.FirstName, 
                person.LastName, 
                person.Gender.ToString(), 
                person.BirthDate.ToString());
            
        }
        
        AnsiConsole.Write(table);
        
    }

    public static void ExceptionExample()
    {
        try
        {
            var lines = File.ReadAllLines("nonexistentfile.txt");
        }
        catch (Exception exception)
        {
            AnsiConsole.WriteException(exception,
                ExceptionFormats.ShortenEverything | 
                ExceptionFormats.ShowLinks);
        }
    }
}