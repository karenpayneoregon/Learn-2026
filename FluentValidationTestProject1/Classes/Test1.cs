namespace FluentValidationTestProject1;

public partial class Test1
{
    /// <summary>
    /// Initializes resources or configurations required for each test in the test class.
    /// </summary>
    /// <remarks>
    /// This method is executed before each test method in the class is run.
    /// It is decorated with the <see cref="TestInitializeAttribute"/> to indicate its purpose.
    /// </remarks>
    [TestInitialize]
    public void Initialization() { }

    /// <summary>
    /// Performs one-time setup for the test class before any test methods are executed.
    /// </summary>
    /// <param name="testContext">
    /// Provides information about and functionality for the current test run.
    /// </param>
    /// <remarks>
    /// This method is executed once for the test class and is decorated with the 
    /// <see cref="ClassInitializeAttribute"/> to indicate its purpose.
    /// </remarks>    
    [ClassInitialize()]
    public static void ClassInitialize(TestContext testContext)
    {
        TestResults = new List<TestContext>();
    }
    public static List<TestContext> TestResults { get; private set; } = [];
}