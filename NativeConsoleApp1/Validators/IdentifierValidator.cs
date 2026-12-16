using FluentValidation;
using NativeConsoleApp1.Interfaces;

namespace NativeConsoleApp1.Validators;

/// <summary>
/// Provides validation rules for objects implementing the <see cref="NativeConsoleApp1.Interfaces.IIdentity"/> interface.
/// </summary>
/// <remarks>
/// This validator ensures that the <see cref="NativeConsoleApp1.Interfaces.IIdentity.Id"/> property
/// is not null and has a value greater than zero.
/// </remarks>
public class IdentifierValidator : AbstractValidator<IIdentity>
{
    public IdentifierValidator()
    {
        RuleFor(x => x.Id)
            .NotNull()
            .GreaterThan(0)
            .WithMessage(( _, index) =>
                $"Index {index} is not a valid " +
                "{PropertyName}.");
    }
}



