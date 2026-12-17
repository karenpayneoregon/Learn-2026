using System.Diagnostics.CodeAnalysis;

namespace NativeConsoleApp1.Models;

public class Person2
{
    public Person2() { }

    [SetsRequiredMembers]
    public Person2(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }

    public required string FirstName { get; init; }
    public required string LastName { get; init; }

    public string Name => $"{FirstName} {LastName}";

    // Omitted for brevity.
}