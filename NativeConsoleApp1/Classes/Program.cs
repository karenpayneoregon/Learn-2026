using SpectreConsoleHelperLibrary;
using System.Runtime.CompilerServices;
using ForTestraitClassLibrary.Classes.Configuration;

namespace NativeConsoleApp1;

internal partial class Program
{
    [ModuleInitializer]
    public static void Init()
    {
        SetupLogging.Development();
        Console.Title = "Learn the Basics";
        SpectreConsoleHelpers.SetEncoding();
    }
}
