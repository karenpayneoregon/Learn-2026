using BasicValidationApp.Classes.Core;
using Spectre.Console;
using BasicValidationClassLibrary.Models;
using BasicValidationClassLibrary.Validators;
using SpectreConsoleInputsLibrary;

namespace BasicValidationApp;

internal partial class Program
{
    static void Main(string[] args)
    {
            
        string firstName = Prompts.GetFirstName(true);
        string lastName = Prompts.GetLastName(true);
        DateOnly? birthDate = Prompts.GetDateOnly("Enter your birth date:");
            
        Person person = new Person()
        {
            FirstName = firstName,
            LastName = lastName,
            BirthDate = birthDate!.Value
        };
            
        var validator = new PersonValidator();
        var validationResult = validator.Validate(person);

        if (validationResult.IsValid)
            AnsiConsole.MarkupLine("[green]Validation succeeded![/]");
        else
        {
            AnsiConsole.MarkupLine("[red]Validation failed![/]");
            foreach (var error in validationResult.Errors)
            {
                AnsiConsole.MarkupLine($"[red]{error.ErrorMessage}[/]");
            }
        }

        SpectreConsoleHelpers.ExitPrompt(Justify.Left);
    }
}