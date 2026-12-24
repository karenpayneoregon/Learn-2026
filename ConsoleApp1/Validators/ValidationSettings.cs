namespace ConsoleApp1.Validators;

public sealed class ValidationSettings
{
    public const string SectionName = "ValidationSettings";

    public int FirstNameMinLength { get; set; }
    public int FirstNameMaxLength { get; set; }
}