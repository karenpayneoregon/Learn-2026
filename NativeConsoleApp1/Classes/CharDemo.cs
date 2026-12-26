using SpectreConsoleHelperLibrary;

namespace NativeConsoleApp1.Classes;

internal class CharDemo
{
    public static void CharAddStringComparisonDemo()
    {

        SpectreConsoleHelpers.PrintPink();

        string str1 = "Hello";
        string str2 = "hello";
        // Case-sensitive comparison
        bool caseSensitiveEqual = str1.Equals(str2);
        Console.WriteLine($"Case-sensitive equal: {caseSensitiveEqual}"); // False
        // Case-insensitive comparison
        bool caseInsensitiveEqual = str1.Equals(str2, StringComparison.OrdinalIgnoreCase);
        Console.WriteLine($"Case-insensitive equal: {caseInsensitiveEqual}"); // True


        const char chA = 'A';
        Console.WriteLine(chA.Equals('a',
            StringComparison.CurrentCultureIgnoreCase));

        char chB = 'B';
        Console.WriteLine('b'.Equals(chB));
    }
}