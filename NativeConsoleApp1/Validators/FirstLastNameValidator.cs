using FluentValidation;
using NativeConsoleApp1.Models;

namespace NativeConsoleApp1.Validators;

/// <summary>
/// Provides validation rules for the <see cref="NativeConsoleApp1.Models.Person3"/> class, 
/// specifically for the first and last name properties.
/// </summary>
/// <remarks>
/// This validator ensures that the first and last names of a <see cref="NativeConsoleApp1.Models.Person3"/> 
/// instance are not empty and meet the minimum length requirement.
/// </remarks>
public class FirstLastNameValidator : AbstractValidator<Person3>
{
    public FirstLastNameValidator()
    {

        RuleFor(x => x.FirstName)
            .NotEmpty()
            .MinimumLength(3);

        RuleFor(x => x.LastName)
            .NotEmpty()
            .MinimumLength(3);

    }
}