using NativeConsoleApp1.Interfaces;

namespace NativeConsoleApp1.Models;

public class Person1 : IIdentity
{
    public int Id
    {
        get => Identifier;
        set => Identifier = value;
    }

    public int Identifier { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
}