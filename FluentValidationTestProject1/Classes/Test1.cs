using Microsoft.VisualStudio.TestPlatform.ObjectModel;

namespace FluentValidationTestProject1;

public partial class Test1
{
    [TestInitialize]
    public void Initialization() { }

    [ClassInitialize()]
    public static void ClassInitialize(TestContext testContext)
    {
        TestResults = new List<TestContext>();
    }
    public static List<TestContext> TestResults { get; private set; } = new List<TestContext>();
}