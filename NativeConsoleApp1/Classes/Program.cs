using SpectreConsoleHelperLibrary;
using System.Runtime.CompilerServices;

namespace NativeConsoleApp1;

internal partial class Program
{
    [ModuleInitializer]
    public static void Init()
    {
        Console.Title = "Learn the Basics";
        SpectreConsoleHelpers.SetEncoding();
    }
}
