using BasicValidationClassLibrary.Models;
using FluentValidation;

namespace BasicValidationClassLibrary.Validators;

/// <summary>
/// Provides validation rules for the <see cref="Person"/> class, 
/// specifically for the first and last name properties.
/// </summary>
/// <remarks>
/// This validator ensures that the first and last names of a <see cref="Person"/> 
/// instance are not empty and meet the minimum length requirement.
/// </remarks>
public class FirstLastNameValidator : AbstractValidator<Person>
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