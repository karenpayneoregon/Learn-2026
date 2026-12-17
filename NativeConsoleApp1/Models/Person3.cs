namespace NativeConsoleApp1.Models;

/// <summary>
/// Represents a person with basic information such as first name, last name, and birthdate.
/// </summary>
/// <remarks>
/// This class is used as a model for various operations, including validation and data manipulation.
/// It is validated using the <see cref="Validators.PersonValidator"/> class, 
/// which ensures that the properties meet specific requirements.
/// </remarks>
public class Person3
{

    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateOnly BirthDate { get; set; } 
}