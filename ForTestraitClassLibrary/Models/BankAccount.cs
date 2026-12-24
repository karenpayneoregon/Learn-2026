namespace ForTestraitsClassLibrary.Models;

public class BankAccount 
{
    public int Id
    {
        get => Identifier;
        set => Identifier = value;
    }

    public int Identifier { get; set; }
    public decimal Balance { get; set; }
    public required string AccountNumber { get; set; }

}