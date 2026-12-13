using NativeConsoleApp1.Classes.Configuration;
using SpectreConsoleHelperLibrary;
using System.Runtime.CompilerServices;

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
