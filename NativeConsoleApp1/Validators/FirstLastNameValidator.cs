using FluentValidation;
using NativeConsoleApp1.Models;

namespace NativeConsoleApp1.Validators;

public class FirstLastNameValidator : AbstractValidator<Person3>
{
    public FirstLastNameValidator()
    {

        RuleFor(x => x.FirstName)
            .NotEmpty().MinimumLength(3);

        RuleFor(x => x.LastName)
            .NotEmpty().MinimumLength(3);

    }
}