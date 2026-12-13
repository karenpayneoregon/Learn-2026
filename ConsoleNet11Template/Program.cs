using ConsoleNet11Template.Classes.Core;
using Spectre.Console;

namespace ConsoleNet11Template
{
    internal partial class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"MainConnection {DataConnections.Instance.MainConnection}");
            SpectreConsoleHelpers.ExitPrompt(Justify.Left);
        }
    }
}