using BasicValidationClassLibrary.Models;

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
}