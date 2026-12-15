using NativeConsoleApp1.Interfaces;

namespace NativeConsoleApp1.Models;

/// <summary>
/// Represents a person with an identity.
/// </summary>
/// <remarks>
/// This class implements the <see cref="Interfaces.IIdentity"/> interface,
/// providing an identifier for the person.
/// </remarks>
public class Person : IIdentity
{
    public int Id
    {
        get => Identifier;
        set => Identifier = value;
    }

    public int Identifier { get; set; }
}