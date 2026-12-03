using ConsoleUserInputSamplesApp.Models;
using FluentValidation;

namespace ConsoleUserInputSamplesApp.Validators;

/// <summary>
/// Provides validation rules for the <see cref="ConsoleUserInputSamplesApp.Models.Person.FirstName"/> property.
/// </summary>
/// <remarks>
/// Ensures that the first name is not empty and meets the minimum length requirement.
/// </remarks>
public class FirstNameValidator : AbstractValidator<Person>
{
    public FirstNameValidator()
    {
        RuleFor(person => person.FirstName)
            .NotEmpty()
            .MinimumLength(3);
    }
}