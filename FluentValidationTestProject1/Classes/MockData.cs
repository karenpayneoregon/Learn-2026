using BasicValidationClassLibrary.Models;
using ForTestraitsClassLibrary.Models;

namespace FluentValidationTestProject1.Classes;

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
    
    public static BankAccount GetValidBankAccount()
        => new BankAccount { AccountNumber = "123456789", Balance = 1000.00m };

}