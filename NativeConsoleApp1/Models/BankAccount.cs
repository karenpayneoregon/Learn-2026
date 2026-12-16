using NativeConsoleApp1.Interfaces;

namespace NativeConsoleApp1.Models;

public class BankAccount : IIdentity
{
    public int Id
    {
        get => Identifier;
        set => Identifier = value;
    }

    public int Identifier { get; set; }
    public decimal Balance { get; set; }
}