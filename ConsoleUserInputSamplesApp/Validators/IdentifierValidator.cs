using ConsoleUserInputSamplesApp.Models;
using FluentValidation;

namespace ConsoleUserInputSamplesApp.Validators;

public class IdentifierValidator : AbstractValidator<Person>
{
    public IdentifierValidator()
    {
        RuleFor(person => person.Id).NotEqual(0);
    }
}