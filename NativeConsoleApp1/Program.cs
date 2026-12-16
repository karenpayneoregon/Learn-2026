using NativeConsoleApp1.Classes;
using NativeConsoleApp1.Classes.Extensions;
using NativeConsoleApp1.Models;
using Spectre.Console;
using SpectreConsoleHelperLibrary;
using System.Diagnostics;
using System.Globalization;
using System.Numerics;
using System.Text;
using ValidationResult = FluentValidation.Results.ValidationResult;

namespace NativeConsoleApp1
{
    internal partial class Program
    {
        static async Task Main(string[] args)
        {
            
            await Task.Delay(1);
            //Samples.ErrorLogging();
            //Samples.RegexAnyNewLineDemo();
            //await Samples.ReadAllLinesDemo();

            Samples.ValidBankAccountValidation();
            Samples.InValidBankAccountValidation();

            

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
