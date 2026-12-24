namespace FluentValidationTestProject1.Classes;

/// <summary>
/// Declarative class for using Trait enum about for traits on test method.
/// </summary>
public class TestTraitsAttribute(params Trait[] traits) : TestCategoryBaseAttribute
{
    public override IList<string> TestCategories => [
        .. traits
            .Select(Enum.GetName)
    ]!;
}

public enum Trait
{
    Person,
    BankAccount,
}