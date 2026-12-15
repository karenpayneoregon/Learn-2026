using NativeConsoleApp1.Interfaces;

namespace NativeConsoleApp1.Models;

public class Person : IIdentity
{
    public int Id
    {
        get => Identifier;
        set => Identifier = value;
    }

    public int Identifier { get; set; }
}