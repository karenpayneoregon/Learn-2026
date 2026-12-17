#nullable disable
using FluentValidation;
using NativeConsoleApp1.Classes.Extensions;
using NativeConsoleApp1.Models;

namespace NativeConsoleApp1.Validators;

/// <summary>
/// Represents a validator for the <see cref="NativeConsoleApp1.Models.Person3"/> class.
/// </summary>
/// <remarks>
/// This class defines validation rules for the <see cref="NativeConsoleApp1.Models.Person3"/> model, 
/// including rules for first and last names as well as the birthdate.
/// It incorporates the <see cref="NativeConsoleApp1.Validators.FirstLastNameValidator"/> 
/// for validating first and last names and uses a custom rule for validating the birthdate.
/// </remarks>
public class PersonValidator : AbstractValidator<Person3>
{
    public PersonValidator()
    {

        Include(new FirstLastNameValidator());
        
        RuleFor<DateOnly>(x => x.BirthDate)
            .BirthDateRule();

    }
}