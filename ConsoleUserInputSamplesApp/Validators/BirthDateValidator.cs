using ConsoleUserInputSamplesApp.Models;
using FluentValidation;
using Microsoft.Extensions.Configuration;

#pragma warning disable CS8602 // Dereference of a possibly null reference.

namespace ConsoleUserInputSamplesApp.Validators;

/// <summary>
/// Provides validation rules for the <see cref="ConsoleUserInputSamplesApp.Models.Person.BirthDate"/> property.
/// </summary>
/// <remarks>
/// Ensures that the birthdate is within a valid range, where the year is greater than a minimum year
/// derived from the application's validation settings and less than or equal to the current year.
/// </remarks>
public class BirthDateValidator : AbstractValidator<Person>
{

    public BirthDateValidator()
    {

        var value = JsonRoot().GetSection(nameof(ValidationSettings)).Get<ValidationSettings>().MinYear;
        var minYear = DateTime.Now.AddYears(value).Year;

        RuleFor(x => x.BirthDate)
            .Must(x => x.Value.Year > minYear && x.Value.Year <= DateTime.Now.Year)
            .WithMessage($"Birth date must be greater than {minYear} " +
                         $"year and less than or equal to {DateTime.Now.Year} ");
    }
}