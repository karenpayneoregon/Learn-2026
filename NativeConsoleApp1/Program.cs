using System.Globalization;
using System.Numerics;
using NativeConsoleApp1.Classes;
using Spectre.Console;
using SpectreConsoleHelperLibrary;
using System.Text;

namespace NativeConsoleApp1
{
    internal partial class Program
    {
        static void Main(string[] args)
        {
            BasicSamples.StringToIntRight();

            
            
            int.TryParsePartial(
                "32C",
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out int result,
                out int consumed);

            string query = "Get %APPDATA%";
            string appdata = Environment.ExpandEnvironmentVariables(query);

            SpectreConsoleHelpers.ExitPromptStandard();
        }

        /// <summary>
        /// Displays an exit message prompting the user to press ENTER to exit the application.
        /// </summary>
        /// <remarks>
        /// This method changes the console text color to yellow for the word "ENTER" and resets it afterward.
        /// </remarks>
        private static void DisplayExitMessage1()
        {
            Console.Write("Press ");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("ENTER");
            Console.ResetColor();

            Console.WriteLine(" to exit");
            Console.ReadLine();
        }

        /// <summary>
        /// Displays an exit message prompting the user to press ENTER to exit the application.
        /// </summary>
        /// <remarks>
        /// This method uses Spectre.Console to format the message with styled text.
        /// </remarks>
        private static void DisplayExitMessage2()
        {
            AnsiConsole.MarkupLine("Press [yellow]ENTER[/] to exit");
            Console.ReadLine();
        }
    }
}
