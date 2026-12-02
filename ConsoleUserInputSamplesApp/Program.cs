using ConsoleUserInputSamplesApp.Classes.Core;
using Spectre.Console;

namespace ConsoleUserInputSamplesApp
{
    internal partial class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            SpectreConsoleHelpers.ExitPrompt(Justify.Left);
        }
    }
}