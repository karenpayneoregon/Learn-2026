using ConsoleUserInputSamplesApp.Models;
using FluentValidation;

namespace ConsoleUserInputSamplesApp.Validators;

/// <summary>
/// Provides validation rules for the <see cref="Person.LastName"/> property.
/// </summary>
/// <remarks>
/// Ensures that the last name is not empty and meets the minimum length requirement.
/// </remarks>
public class LastNameValidator : AbstractValidator<Person>
{
    public LastNameValidator()
    {
        RuleFor(person => person.LastName)
            .NotEmpty()
            .MinimumLength(3);
    }
}