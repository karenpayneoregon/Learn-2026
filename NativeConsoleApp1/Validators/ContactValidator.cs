using FluentValidation;
using NativeConsoleApp1.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace NativeConsoleApp1.Validators
{
    /// <summary>
    /// Provides validation rules for the <see cref="Contact"/> model.
    /// </summary>
    /// <remarks>
    /// This class defines a set of rules to validate the properties of a <see cref="Contact"/> object.
    /// It ensures that required fields are populated, values conform to expected formats, and constraints such as date ranges are respected.
    /// </remarks>
    public class ContactValidator : AbstractValidator<Contact>
    {
        public ContactValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Id must be greater than zero.");

            RuleFor(x => x.FirstName)
                .NotEmpty()
                .WithMessage("First name is required.");

            RuleFor(x => x.LastName)
                .NotEmpty()
                .WithMessage("Last name is required.");

            RuleFor(x => x.Phone)
                .NotEmpty()
                .WithMessage("Phone number is required.");

            RuleFor(x => x.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Email address is required.")
                .EmailAddress()
                .WithMessage("Email address is invalid.");

            RuleFor(x => x.BirthDate)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Birth date is required.")
                .Must(date => date.Date <= DateTime.Today)
                .WithMessage("Birth date cannot be in the future.");
        }
    }
}
