using NativeConsoleApp1.Classes;
using NativeConsoleApp1.Classes.Extensions;
using NativeConsoleApp1.Models;
using Spectre.Console;
using SpectreConsoleHelperLibrary;
using System.Diagnostics;
using System.Globalization;
using System.Numerics;
using System.Text;
using NativeConsoleApp1.Validators;
using Serilog;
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

            //Samples.ValidBankAccountValidation();
            //Samples.InValidBankAccountValidation();
            //ValidatePersonInput();

            //Samples.CsvValidation();
            //Samples.ImportContactsWithValidation();

            //Samples.IntegerTryParsePartialDemo();

            //Console.WriteLine();

            //Samples.DecimalTryParsePartialDemo();

            //Console.WriteLine();

            //Samples.DemoLinesInString();
            //NumberDemos.DemoLinesInString();

            //CollectionSamples.EqualityComparerByBirthDateDemo();
            //CollectionSamples.EqualityComparerByNameDemo();

            //RegularExpressionDemos.RegexAnyNewLineDemo();

            //ExtensionBlockIndexers.Demo();

            LabeledSample.Start();


            string query = "Get %APPDATA%";
            string appdata = Environment.ExpandEnvironmentVariables(query);

            SpectreConsoleHelpers.ExitPromptStandard();
        }
        
        




        /// <summary>
        /// Validates user input for a person object and displays validation errors if any.
        /// </summary>
        /// <remarks>
        /// This method repeatedly prompts the user for input until the input is valid or the maximum number of attempts is exceeded.
        /// Validation errors are displayed in the console for each invalid input.
        /// </remarks>
    private static void ValidatePersonInput()
    {
        int tried = 0;
        while (true)
        {
            ValidationResult result = PersonSamples.GetPerson();
            if (!result.IsValid )
            {
                foreach (var error in result.Errors)
                {
                    //Console.WriteLine(error.ErrorMessage);
                }

                AnsiConsole.MarkupLine("Press [yellow]ENTER[/] to try again");
                Console.ReadLine();
                tried++;

                if (tried >=3)
                {
                    Console.WriteLine("Exceeded maximum attempts");
                    break;
                }
            }
            else
            {
                Console.WriteLine("Valid model");
                break;
            }
        }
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
