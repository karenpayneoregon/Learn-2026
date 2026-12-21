#nullable disable
using BasicValidationClassLibrary.Models;
using FluentValidation;

namespace BasicValidationClassLibrary.Validators;
    
/// <summary>
/// Validates first and last names and ensures the birthdate is before the current date.
/// </summary>
/// <remarks>Uses the first and last name rules from FirstLastNameValidator and requires the birth date to be
/// earlier than today.</remarks>
public class PersonValidator : AbstractValidator<Person>
{
    public PersonValidator()
    {

        Include(new FirstLastNameValidator());
        
        RuleFor(x => x.BirthDate)
            .LessThan(DateOnly.FromDateTime(DateTime.Now));

    }
}