using ConsoleUserInputSamplesApp.Models;
using FluentValidation;

namespace ConsoleUserInputSamplesApp.Validators;

/// <summary>
/// Provides validation rules for the <see cref="Person"/> class.
/// </summary>
/// <remarks>
/// This validator combines multiple specific validators, including:
/// <list type="bullet">
/// <item><see cref="FirstNameValidator"/> for validating the <see cref="Person.FirstName"/> property.</item>
/// <item><see cref="LastNameValidator"/> for validating the <see cref="Person.LastName"/> property.</item>
/// <item><see cref="BirthDateValidator"/> for validating the <see cref="Person.BirthDate"/> property.</item>
/// </list>
/// </remarks>
public class PersonValidator : AbstractValidator<Person>
{
    public PersonValidator()
    {
        Include(new FirstNameValidator());
        Include(new LastNameValidator());
        Include(new BirthDateValidator());
    }
}