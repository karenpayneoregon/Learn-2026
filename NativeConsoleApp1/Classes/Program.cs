using SpectreConsoleHelperLibrary;
using System.Runtime.CompilerServices;
using ForTestraitClassLibrary.Classes.Configuration;

namespace NativeConsoleApp1;

internal partial class Program
{
    /// <summary>
    /// Initializes development logging, console settings, and console encoding.
    /// </summary>
    /// <remarks>Runs automatically when the module initializes.</remarks>
    [ModuleInitializer]
    public static void Init()
    {
        SetupLogging.Development();
        Console.Title = "Learn the Basics";
        SpectreConsoleHelpers.SetEncoding();
    }
}
