using FluentValidation;
using ForTestraitsClassLibrary.Models;

namespace ForTestraitsClassLibrary.Validators;

/// <summary>
/// Validates instances of the <see cref="BankAccount"/> class.
/// </summary>
/// <remarks>
/// This class defines validation rules for the <see cref="BankAccount"/> model, ensuring that its properties
/// adhere to specified business requirements. For example, it enforces that the account balance is non-negative
/// and that the identifier is not zero.
///
/// Identifier rule for edit not add
/// Balance rule for edit not add
/// </remarks>
public class BankAccountValidator : AbstractValidator<BankAccount>
{
    public BankAccountValidator()
    {
        
        RuleSet("Identifier", () =>
        {
            RuleFor(account => account.Id)
                .NotEqual(0)
                .WithMessage("Id must not be zero.");
        });

        RuleSet("Balance", () =>
        {
            RuleFor(account => account.Balance)
                .GreaterThan(0)
                .WithMessage("Balance must be greater than zero.");
        });

    }
}