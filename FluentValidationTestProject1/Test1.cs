using BasicValidationClassLibrary.Models;
using BasicValidationClassLibrary.Validators;
using FluentValidation.Results;

namespace FluentValidationTestProject1
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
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

        [TestMethod]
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

        [TestMethod]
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
