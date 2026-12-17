using FluentValidation.Results;
using NativeConsoleApp1.Models;
using NativeConsoleApp1.Validators;
using SpectreConsoleHelperLibrary;
using SpectreConsoleInputsLibrary;
using System;
using System.Collections.Generic;
using System.Text;

namespace NativeConsoleApp1.Classes
{
    /// <summary>
    /// Provides methods for creating and validating instances of the <see cref="NativeConsoleApp1.Models.Person3"/> class.
    /// </summary>
    /// <remarks>
    /// This class interacts with user inputs and utilizes a validator to ensure the validity of the created <see cref="NativeConsoleApp1.Models.Person3"/> objects.
    /// </remarks>
    internal class PersonSamples
    {
        /// <summary>
        /// Creates and validates an instance of the <see cref="NativeConsoleApp1.Models.Person3"/> class based on user input.
        /// </summary>
        /// <remarks>
        /// This method interacts with the user to collect details for a <see cref="NativeConsoleApp1.Models.Person3"/> object,
        /// such as first name, last name, and birthdate. It then validates the created object using the <see cref="NativeConsoleApp1.Validators.PersonValidator"/>.
        /// </remarks>
        /// <returns>
        /// A <see cref="FluentValidation.Results.ValidationResult"/> representing the outcome of the validation.
        /// </returns>
        public static ValidationResult GetPerson()
        {
            Console.Clear();

            SpectreConsoleHelpers.PrintPink();

            Person3 person = new();
            
            string firstName = Prompts.GetFirstName(true);
            string lastName = Prompts.GetLastName(true);
            DateOnly? birthDate = Prompts.GetDateOnly();
            
            person.FirstName = firstName;
            person.LastName = lastName;
            person.BirthDate = birthDate ?? default;
            
            var validator = new PersonValidator();
            
            return validator.Validate(person);
        }
    }
}
