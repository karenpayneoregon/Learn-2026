using Spectre.Console;
using FluentValidation;
using NativeConsoleApp1.Models;
using NativeConsoleApp1.Validators;
using ValidationResult = FluentValidation.Results.ValidationResult;

namespace NativeConsoleApp1.Classes.Extensions
{
    public static class BankAccountValidations
    {

        /// <summary>
        /// Validates the specified <see cref="BankAccount"/> instance against all defined validation rules.
        /// </summary>
        /// <param name="account">The <see cref="BankAccount"/> instance to validate.</param>
        /// <returns>
        /// A <see cref="FluentValidation.Results.ValidationResult"/> containing the results of the validation.
        /// If the validation succeeds, <see cref="FluentValidation.Results.ValidationResult.IsValid"/> will be <c>true</c>;
        /// otherwise, it will be <c>false</c>, and the <see cref="FluentValidation.Results.ValidationResult.Errors"/> property
        /// will contain the validation errors.
        /// </returns>
        /// <remarks>
        /// This method uses the <see cref="BankAccountValidator"/> to validate the <paramref name="account"/> instance
        /// against all available rule sets.
        ///
        /// An asterisk ("*") is used to indicate that all rule sets should be included in the validation process.
        /// </remarks>
        public static ValidationResult AllRules(this BankAccount account)
        {
            var validator = new BankAccountValidator();
            return validator.Validate(account, options 
                => options.IncludeRuleSets("*"));
        }

        /// <summary>
        /// Validates the specified <see cref="BankAccount"/> instance against the provided validation rule sets.
        /// </summary>
        /// <param name="account">The <see cref="BankAccount"/> instance to validate.</param>
        /// <param name="rules">
        /// An array of rule set names to apply during validation. Each rule set corresponds to a specific set of validation rules.
        /// </param>
        /// <returns>
        /// A <see cref="FluentValidation.Results.ValidationResult"/> containing the results of the validation.
        /// If the validation succeeds, <see cref="FluentValidation.Results.ValidationResult.IsValid"/> will be <c>true</c>;
        /// otherwise, it will be <c>false</c>, and the <see cref="FluentValidation.Results.ValidationResult.Errors"/> property
        /// will contain the validation errors.
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Thrown when no rule set names are provided in the <paramref name="rules"/> parameter.
        /// </exception>
        /// <remarks>
        /// This method uses the <see cref="BankAccountValidator"/> to validate the <paramref name="account"/> instance
        /// against the specified rule sets. At least one rule set name must be provided.
        /// </remarks>
        public static ValidationResult SelectedRules(this BankAccount account, params string[] rules)
        {
            if (rules == null || rules.Length == 0)
            {
                throw new ArgumentException("At least one rule set name must be provided.", nameof(rules));
            }

            var validator = new BankAccountValidator();


            return validator.Validate(account, options 
                => options.IncludeRuleSets(rules));
        }

        /// <summary>
        /// Determines whether the validation result indicates a successful validation.
        /// </summary>
        /// <param name="result">The <see cref="FluentValidation.Results.ValidationResult"/> to evaluate.</param>
        /// <returns>
        /// <c>true</c> if the validation result is valid; otherwise, <c>false</c>.
        /// </returns>
        /// <remarks>
        /// This method checks the <see cref="FluentValidation.Results.ValidationResult.IsValid"/> property
        /// to determine if the validation passed without any errors.
        /// </remarks>
        public static bool IsValid(this ValidationResult result) => result.IsValid;
        
        /// <summary>
        /// Prints the validation errors from the specified <see cref="FluentValidation.Results.ValidationResult"/> instance
        /// to the console using Spectre.Console.
        /// </summary>
        /// <param name="result">
        /// The <see cref="FluentValidation.Results.ValidationResult"/> instance containing the validation errors to print.
        /// </param>
        /// <remarks>
        /// If the <paramref name="result"/> is valid (i.e., <see cref="FluentValidation.Results.ValidationResult.IsValid"/> is <c>true</c>),
        /// this method does nothing. Otherwise, it iterates through the <see cref="FluentValidation.Results.ValidationResult.Errors"/> collection
        /// and prints each error's property name and error message in a formatted manner.
        /// </remarks>
        public static void PrintErrors(this ValidationResult result)
        {
            if (result.IsValid) return;
            foreach (var error in result.Errors)
            {
                AnsiConsole.MarkupLine($"{error.PropertyName,-14} [red]Error:[/] {error.ErrorMessage}");
            }
        }
    }
}
