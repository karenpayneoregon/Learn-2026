using BasicValidationClassLibrary.Models;
using BasicValidationClassLibrary.Validators;
using FluentValidation.Results;
using FluentValidationTestProject1.Classes;
using ForTestraitsClassLibrary.Models;
using ForTestraitsClassLibrary.Validators;
namespace FluentValidationTestProject1
{
    [TestClass]
    public sealed partial class Test1
    {
        /// <summary>
        /// Tests the validation logic for the <see cref="ForTestraitsClassLibrary.Models.BankAccount"/> model.
        /// </summary>
        /// <remarks>
        /// This test ensures that a valid bank account passes validation using the <see cref="ForTestraitsClassLibrary.Validators.BankAccountValidator"/>.
        /// It verifies that the validation rules defined for the <see cref="ForTestraitsClassLibrary.Models.BankAccount"/> class are functioning as expected.
        /// </remarks>
        /// <example>
        /// A valid bank account with a non-zero balance and a valid account number should pass validation.
        /// </example>
        [TestMethod]
        [TestTraits(Trait.BankAccount)]
        public void TestValidateBankAccount()
        {
            // Arrange
            BankAccount validBankAccount = new BankAccount { AccountNumber = "123456789", Balance = 1000.00m };
            BankAccountValidator validator = new BankAccountValidator();

            // Act
            ValidationResult validResult = validator.Validate(validBankAccount);

            // Assert
            Assert.IsTrue(validResult.IsValid, "Expected valid bank account to pass validation.");
        }

        /// <summary>
        /// Tests the validation logic for the <see cref="BasicValidationClassLibrary.Models.Person"/> model.
        /// </summary>
        /// <remarks>
        /// This test ensures that a valid person passes validation and an invalid person fails validation
        /// using the <see cref="BasicValidationClassLibrary.Validators.PersonValidator"/>.
        /// It verifies that the validation rules defined for the <see cref="BasicValidationClassLibrary.Models.Person"/> class
        /// are functioning as expected.
        /// </remarks>
        /// <example>
        /// A valid person with non-empty first and last names and a birthdate in the past should pass validation.
        /// An invalid person with empty names or a future birthdate should fail validation.
        /// </example>
        [TestMethod]
        [TestTraits(Trait.Person)]
        public void TestValidatePerson()
        {
            // Arrange
            var validPerson = MockData.GetValidPerson();
            var invalidPerson = MockData.GetInvalidPerson();
            var validator = new PersonValidator();

            // Act
            var validResult = validator.Validate(validPerson);
            var invalidResult = validator.Validate(invalidPerson);

            // Assert
            Assert.IsTrue(validResult.IsValid, "Expected valid person to pass validation.");
            Assert.IsFalse(invalidResult.IsValid, "Expected invalid person to fail validation.");
        }

        /// <summary>
        /// Tests the validation of a <see cref="Person"/> object with a future birthdate.
        /// </summary>
        /// <remarks>
        /// This test ensures that the <see cref="PersonValidator"/> correctly identifies
        /// a <see cref="Person"/> object with a birthdate set in the future as invalid.
        /// </remarks>
        /// <example>
        /// A <see cref="Person"/> object with a birthdate one year in the future is used
        /// to validate that the <see cref="PersonValidator"/> rejects it.
        /// </example>
        /// <seealso cref="PersonValidator"/>
        /// <seealso cref="Person"/>
        [TestMethod]
        [TestTraits(Trait.Person)]
        public void TestValidatePersonWithFutureBirthDate()
        {
            // Arrange
            Person person = MockData.GetInvalidPerson();
            PersonValidator validator = new PersonValidator();

            // Act
            ValidationResult result = validator.Validate(person);

            // Assert
            Assert.IsFalse(result.IsValid, "Expected person with future birth date to fail validation.");
        }

        /// <summary>
        /// Validates a <see cref="Person"/> object with empty first and last names.
        /// </summary>
        /// <remarks>
        /// This test ensures that a <see cref="Person"/> object with empty names fails validation
        /// using the <see cref="PersonValidator"/>.
        /// </remarks>
        /// <example>
        /// The test uses a mock data method <see cref="MockData.GetInvalidPerson"/> to create a
        /// <see cref="Person"/> with empty names and validates it using <see cref="PersonValidator"/>.
        /// </example>
        /// <seealso cref="Person"/>
        /// <seealso cref="PersonValidator"/>
        /// <seealso cref="MockData.GetInvalidPerson"/>
        [TestMethod]
        [TestTraits(Trait.Person)]
        public void TestValidatePersonWithEmptyNames()
        {
            // Arrange
            Person person = MockData.GetInvalidPerson();
            PersonValidator validator = new PersonValidator();
            // Act
            ValidationResult result = validator.Validate(person);
            // Assert
            Assert.IsFalse(result.IsValid, "Expected person with empty names to fail validation.");
        }
    }
    
    public static class MockData
    {
        public static Person GetValidPerson()
        {
            return new Person
            {
                FirstName = "John",
                LastName = "Doe",
                BirthDate = DateOnly.FromDateTime(DateTime.Now.AddYears(-30))
            };
        }
        public static Person GetInvalidPerson()
        {
            return new Person
            {
                FirstName = "",
                LastName = "",
                BirthDate = DateOnly.FromDateTime(DateTime.Now.AddYears(1)) // Future date
            };
        }
    }       
}
