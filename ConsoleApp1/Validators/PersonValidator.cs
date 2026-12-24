using FluentValidation;
using Microsoft.Extensions.Options;

namespace ConsoleApp1.Validators;


public class PersonValidator : AbstractValidator<Person>
{
    public PersonValidator(IOptions<ValidationSettings> options)
    {
        var settings = options.Value;

        RuleFor(x => x.FirstName)
            .NotEmpty()
            .MaximumLength(settings.FirstNameMaxLength)
            .MinimumLength(settings.FirstNameMinLength);
    }
}