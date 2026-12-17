using NativeConsoleApp1.Classes.Extensions;
using NativeConsoleApp1.Interfaces;

namespace NativeConsoleApp1.Models;

/// <summary>
/// Represents a person with identifiable properties such as first name, last name, and a unique identifier.
/// </summary>
/// <remarks>
/// This class implements the <see cref="IIdentity"/> interface, 
/// ensuring that it provides a unique identifier.
/// </remarks>
public class Person : IIdentity
{
    public int Id
    {
        get => Identifier;
        set => Identifier = value;
    }

    public int Identifier { get; set; }
    public required string FirstName
    {
        get;
        set => field = value.CapitalizeFirstLetter()!;
    }
    public required string LastName
    {
        get;
        set => field = value.CapitalizeFirstLetter()!;
    }
    
}