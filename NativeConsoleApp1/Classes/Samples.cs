using NativeConsoleApp1.Classes.Extensions;
using NativeConsoleApp1.Models;
using NativeConsoleApp1.Validators;
using Serilog;
using Spectre.Console;
using SpectreConsoleHelperLibrary;
using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using ValidationResult = FluentValidation.Results.ValidationResult;

namespace NativeConsoleApp1.Classes;

public partial class Samples
{
    /// <summary>
    /// Demonstrates an incorrect attempt to parse a string into an integer, 
    /// showcasing exception handling for invalid formats and unexpected errors.
    ///
    /// Never use this method in production code; it is intended for educational purposes.
    /// 
    /// </summary>
    /// <remarks>
    /// This method attempts to parse a non-numeric string into an integer using <see cref="int.Parse(string)"/>.
    /// If the string is not in a valid numeric format, a <see cref="FormatException"/> is caught and handled.
    /// Any other unexpected exceptions are also caught and displayed using the Spectre.Console helper.
    /// </remarks>
    public static void StringToIntWrong1()
    {

        SpectreConsoleHelpers.PrintPink();
        
        try
        {
            var invalidNumber = "abc123";
            var result = int.Parse(invalidNumber);
            Console.WriteLine($"Parsed number: {result}");
        }
        catch (FormatException ex)
        {
            SpectreConsoleHelpers.ErrorPill(Justify.Left, "Invalid format", ex);
        }
        catch (Exception ex)
        {
            SpectreConsoleHelpers.ErrorPill(Justify.Left, "An unexpected error occurred", ex);
        }
    }

    /// <summary>
    /// Demonstrates an incorrect attempt to parse a string into an integer after removing non-digit characters,
    /// showcasing exception handling for invalid formats and unexpected errors.
    /// 
    /// Never use this method in production code; it is intended for educational purposes.
    /// 
    /// </summary>
    /// <remarks>
    /// This method removes all non-digit characters from a string using <see cref="RemoveNonDigits(string)"/> 
    /// and then attempts to parse the resulting string into an integer using <see cref="int.Parse(string)"/>.
    /// If the string is not in a valid numeric format, a <see cref="FormatException"/> is caught and handled.
    /// Any other unexpected exceptions are also caught and displayed using the Spectre.Console helper.
    /// </remarks>
    /// <exception cref="FormatException">Thrown when the resulting string is not in a valid numeric format.</exception>
    /// <exception cref="Exception">Thrown when an unexpected error occurs during parsing.</exception>
    public static void StringToIntWrong2()
    {

        SpectreConsoleHelpers.PrintPink();
        
        try
        {
            var invalidNumber = RemoveNonDigits("abc123");
            var result = int.Parse(invalidNumber);
            Console.WriteLine($"Parsed number: {result}");
        }
        catch (FormatException ex)
        {
            SpectreConsoleHelpers.ErrorPill(Justify.Left, "Invalid format", ex);
        }
        catch (Exception ex)
        {
            SpectreConsoleHelpers.ErrorPill(Justify.Left, "An unexpected error occurred", ex);
        }
    }

    /// <summary>
    /// Removes all non-digit characters from the specified string.
    /// </summary>
    /// <param name="value">The input string from which non-digit characters will be removed.</param>
    /// <returns>A string containing only the digit characters from the input string.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the <paramref name="value"/> is <c>null</c>.</exception>
    /// <remarks>
    /// This method filters the input string to retain only characters that are digits.
    /// It uses <see cref="char.IsDigit(char)"/> to determine whether a character is a digit.
    /// </remarks>
    public static string RemoveNonDigits(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return string.Concat(value.Where(char.IsDigit));
    }


    /// <summary>
    /// Demonstrates a correct approach to safely parse a string into an integer using <see cref="int.TryParse(string, out int)"/>.
    /// </summary>
    /// <remarks>
    /// This method attempts to parse a string into an integer using <see cref="int.TryParse(string, out int)"/>.
    /// If the string is not in a valid numeric format, it handles the failure gracefully without throwing exceptions.
    /// Additionally, it uses <see cref="SpectreConsoleHelperLibrary.SpectreConsoleHelpers.ErrorPill(Spectre.Console.Justify, string, System.Exception)"/>
    /// to display an error message for invalid formats.
    /// </remarks>
    public static void StringToIntRight()
    {

        SpectreConsoleHelpers.PrintPink();
        
        var invalidNumber = "abc123";

        // conventional if statement
        if (int.TryParse(invalidNumber, out var result))
        {
            Console.WriteLine($"Parsed number: {result}");
        }
        else
        {
            Console.WriteLine($"Invalid value {invalidNumber}");
        }

        invalidNumber = "123";
        // using the ternary operator
        Console.WriteLine(int.TryParse(invalidNumber, out var result1)
            ? $"Parsed number: {result1}"
            : $"Invalid value {invalidNumber}");
    }

    /// <summary>
    /// Logs an exception using Serilog and displays a confirmation message in the console.
    /// </summary>
    /// <remarks>
    /// This method demonstrates how to log an exception using the Serilog library. 
    /// It catches a test exception and logs it with an error message.
    /// </remarks>
    /// <exception cref="InvalidOperationException">
    /// Thrown to simulate an error for logging purposes.
    /// </exception>
    public static void ErrorLogging()
    {

        SpectreConsoleHelpers.PrintPink();
        
        try
        {
            throw new InvalidOperationException("This is a test exception for logging.");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "An error occurred in the application.");
            Console.WriteLine("Error logged successfully.");
        }
    }

    /// <summary>
    /// Demonstrates the use of <see cref="int.TryParsePartial(string, NumberStyles, IFormatProvider, out int, out int)"/> 
    /// to parse a string into an integer while also determining the number of characters consumed during parsing.
    /// </summary>
    /// <remarks>
    /// This method processes a list of temperature strings containing numeric and non-numeric characters.
    /// It uses the <c>TryParsePartial</c> method to extract the numeric portion of each string, 
    /// determine the number of characters consumed during parsing, and display the results.
    /// </remarks>
    public static void IntegerTryParsePartialDemo()
    {

        SpectreConsoleHelpers.PrintPink();
        
        List<string> temperatures = ["32C", "45F", "28C"];

        foreach (var (index, temperature) in temperatures.Index())
        {

            int.TryParsePartial(
                temperature,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out int result,
                out int consumed);
            var lastCharacter = temperature[^1];

            AnsiConsole.MarkupLine($"{index,-4}Temperature: [yellow]{result}[/][green bold]{lastCharacter}[/]");
            Log.Information("Temperature {T} last char {LC}", result, lastCharacter);
        }
    }

    public static void DemoLinesInString()
    {
        SpectreConsoleHelpers.PrintPink();
        
        string text = """
                      Line 1
                      Line 2
                      Line 3
                      """;
        var lines = text.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        foreach (var (index, line) in lines.Index())
        {
            AnsiConsole.MarkupLine($"{index,-4}Line: [yellow]{line}[/]");
            Log.Information("Line {Index}: {Line}", index, line);
        }
    }

    public static void DecimalTryParsePartialDemo()
    {

        SpectreConsoleHelpers.PrintPink();

        List<string> temperatures = ["32.9C", "45.3F", "28.6C"];

        foreach (var (index, temperature) in temperatures.Index())
        {

            decimal.TryParsePartial(
                temperature,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out decimal result,
                out int consumed);
            var lastCharacter = temperature[^1];

            AnsiConsole.MarkupLine($"{index,-4}Temperature: [yellow]{result}[/][green bold]{lastCharacter}[/]");
            Log.Information("Temperature {T} last char {LC}", result, lastCharacter);
        }
    }
    /// <summary>
    /// Demonstrates how to format a numeric value as a string using different culture-specific format providers.
    /// </summary>
    /// <remarks>
    /// This method showcases the use of <see cref="CultureInfo.InvariantCulture"/>, 
    /// <see cref="CultureInfo.CurrentCulture"/>, and specific cultures such as "en-US" and "fr-FR" 
    /// to format a numeric value with two decimal places.
    /// </remarks>
    public static void FormatProviderDemo()
    {

        SpectreConsoleHelpers.PrintPink();
        
        var number = 1_234_567.89;

        // Using InvariantCulture
        var invariantFormatted = number.ToString("N2", CultureInfo.InvariantCulture);
        AnsiConsole.MarkupLine($"[green]InvariantCulture:[/] {invariantFormatted}");

        // Using CurrentCulture
        var currentFormatted = number.ToString("N2", CultureInfo.CurrentCulture);
        AnsiConsole.MarkupLine($"  [green]CurrentCulture:[/] {currentFormatted}");

        // Using US Culture
        var usCulture = CultureInfo.GetCultureInfo("en-US");
        var usFormatted = number.ToString("N2", usCulture);
        AnsiConsole.MarkupLine($"      [green]US Culture:[/] {usFormatted}");

        // Using French Culture
        var frenchCulture = CultureInfo.GetCultureInfo("fr-FR");
        var frenchFormatted = number.ToString("N2", frenchCulture);
        AnsiConsole.MarkupLine($"  [green]French Culture:[/] {frenchFormatted}");
    }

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

    /// <summary>
    /// Demonstrates the use of <see cref="RegexOptions.AnyNewLine"/> to handle 
    /// all Unicode newline sequences as line terminators in regular expressions.
    ///
    /// https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-11/libraries#anynewline-option
    /// 
    /// </summary>
    /// <remarks>
    /// This method uses a regular expression pattern to match lines in a text 
    /// containing various newline sequences, such as \r\n, \u0085, and \u2028.
    /// The <see cref="RegexOptions.AnyNewLine"/> option ensures that these 
    /// sequences are treated as line terminators.
    /// </remarks>
    public static void RegexAnyNewLineDemo()
    {

        SpectreConsoleHelpers.PrintPink();


        string text = "line1\r\nline2\u0085line3\u2028line4";

        // RegexOptions.AnyNewLine makes ^, $, and . treat all Unicode newline
        // sequences as line terminators, not just \n.
        var matches = LinePattern().Matches(text);

        foreach (Match match in matches)
        {
            AnsiConsole.MarkupLine($"  [bold green]Match:[/] {match.Value}");
        }

        AnsiConsole.MarkupLine($"  [bold green]Count:[/] {matches.Count}");        
    }

    /// <summary>
    /// Creates a regular expression to match lines that start with "line" followed by a digit.
    /// </summary>
    /// <remarks>
    /// This method generates a compiled regular expression with the pattern <c>^line\d$</c>, 
    /// which matches lines that begin with "line" and end with a single digit. 
    /// The regular expression is configured with <see cref="RegexOptions.Multiline"/> 
    /// and <see cref="RegexOptions.AnyNewLine"/> to handle multiple lines and all Unicode newline sequences.
    /// </remarks>
    /// <returns>
    /// A <see cref="Regex"/> instance configured with the specified pattern and options.
    /// </returns>
    [GeneratedRegex(@"^line\d$", RegexOptions.Multiline | RegexOptions.AnyNewLine)]
    private static partial Regex LinePattern();

    /// <summary>
    /// Demonstrates the use of a key-based equality comparer to identify and group tuples by their name.
    /// </summary>
    /// <remarks>
    /// This method creates an equality comparer using <see cref="EqualityComparer{T}.Create(Func{T, TKey})"/> 
    /// to compare tuples based on their <c>Name</c> property. A <see cref="HashSet{T}"/> is then used to store 
    /// tuples, ensuring that only one tuple per unique name is added.
    /// </remarks>
    public static void EqualityComparerNet11Demo()
    {

        SpectreConsoleHelpers.PrintPink();

        // Create an equality comparer based on a key selector
        var byName = EqualityComparer<(string Name, int Age)>
            .Create(p => p.Name);

        var people = new HashSet<(string Name, int Age)>(byName)
        {
            ("Karen", 30),
            ("Bob", 25),
            ("Karen", 40), // Duplicate by name — not added
        };

        Console.WriteLine(people.Count); // 2 

    }


    /// <summary>
    /// Reads all lines from a specified text file asynchronously and displays them in the console.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>

    public static async Task ReadAllLinesDemo()
    {

        SpectreConsoleHelpers.PrintPink();
        
        const string path = "TextFiles\\People.txt";

        if (!File.Exists(path))
        {
            AnsiConsole.MarkupLine($"[red]File not found: {path}[/]");
            return;
        }

        var cancellationTokenSource = new CancellationTokenSource(new TimeSpan(0, 0, 30));
        var cancellationToken = cancellationTokenSource.Token;
        var lines = await File.ReadAllLinesAsync(path, cancellationToken);

        for (var index = 0; index < lines.Length; index++)
        {
            AnsiConsole.MarkupLine($"[green]{index + 1,2}[/]: {lines[index]}");
        }

        AnsiConsole.MarkupLine($"\nTotal lines: {lines.Length}");
    }

    /// <summary>
    /// Demonstrates how to execute external processes asynchronously and capture their output.
    /// </summary>
    /// <remarks>
    /// This method showcases the usage of <see cref="Process.RunAndCaptureTextAsync(string, string[])"/> 
    /// to run external commands such as "git --version", "cmd.exe /c type TextFiles\\People.txt", 
    /// and "dotnet --help". It captures the standard output and error streams, and processes the results.
    /// </remarks>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    public static async Task RunAndCaptureTextAsyncDemo()
    {

        SpectreConsoleHelpers.PrintPink();
        
        var result = await Process.RunAndCaptureTextAsync(
            "git", ["--version"]);

        if (result.ExitStatus.ExitCode == 0)
            Console.WriteLine(result.StandardOutput.TrimEnd());


        var result1 = await Process.RunAndCaptureTextAsync(
            "cmd.exe",
            ["/c", "type", "TextFiles\\People.txt"]);

        Console.WriteLine(result1.ExitStatus.ExitCode == 0 ?
            result1.StandardOutput : result1.StandardError);


        var output = Process.RunAndCaptureText(
            "dotnet", ["--help"]);
        if (output.ExitStatus.ExitCode == 0)
            Console.WriteLine(output.StandardOutput.TrimEnd());
    }

    /// <summary>
    /// Validates a bank account instance and displays the validation results.
    /// </summary>
    /// <remarks>
    /// This method creates a <see cref="BankAccount"/> instance and validates it using the <see cref="BankAccountValidations.AllRules(BankAccount)"/> extension method.
    /// If the validation succeeds, a success message is displayed. Otherwise, the validation errors are enumerated and displayed.
    /// </remarks>
    public static void ValidBankAccountValidation()
    {

        SpectreConsoleHelpers.PrintPink();
        
        BankAccount account = new()
        {
            Id = 1,
            Balance = 10m
        };

        ValidationResult validationResult = account.AllRules();
        
        if (validationResult.IsValid)
        {
            Console.WriteLine("Bank account is valid.");
        }
        else
        {
            Console.WriteLine("Bank account is invalid:");
            foreach (var error in validationResult.Errors)
            {
                Console.WriteLine($" - {error.ErrorMessage}");
                Log.Information("Validation error: {ErrorMessage}", 
                    error.ErrorMessage);
            }
        }
    }
    
    /// <summary>
    /// Validates a bank account using specific validation rules and logs the results.
    /// </summary>
    /// <remarks>
    /// This method creates a <see cref="BankAccount"/> instance, applies the "Balance" validation rule,
    /// and logs whether the account is valid or invalid. If invalid, it outputs the validation errors.
    /// </remarks>
    public static void InValidBankAccountValidation()
    {

        SpectreConsoleHelpers.PrintPink();
        
        BankAccount account = new()
        {
            Id = 0,
            Balance = 0m
        };

        ValidationResult validationResult = account.SelectedRules("Balance");

        if (validationResult.IsValid)
        {
            Console.WriteLine("Bank account is valid.");
        }
        else
        {
            Console.WriteLine("Bank account is invalid:");
            foreach (var error in validationResult.Errors)
            {
                Console.WriteLine($" - {error.ErrorMessage}");
                Log.Information("Validation error: {ErrorMessage}", 
                    error.ErrorMessage);
            }
        }
    }

    public static void CsvValidation()
    {
        DateTime? date1 = Conversions.ConvertToDateTime("12/17/2012 10:15:57 PM");
        DateTime? date2 = Conversions.ConvertToDateTime("2/25/1998 2:45:55 AM");
    }

    public static void ValidateContact()
    {
        Contact contact = new()
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            BirthDate = new DateTime(1990, 1, 1),
            Phone = "123-456-7890",
            Email = "john.doe@example.com"
        };

        ContactValidator validator = new();
        var result = validator.Validate(contact);

        if (result.IsValid)
        {
            Console.WriteLine("Contact is valid.");
        }
        else
        {
            Console.WriteLine("Contact is invalid:");
            foreach (var error in result.Errors)
            {
                Console.WriteLine($" - {error.ErrorMessage}");
            }
        }
    }

    public static void ImportContactsWithValidation()
    {
        ContactValidator validator = new();
        ContactImporter importer = new(validator);

        var result = importer.Import("TextFiles\\Contacts.csv");

        Console.WriteLine($"Imported: {result.SuccessCount}");
        Console.WriteLine($"Rejected: {result.ErrorCount}");
        Console.WriteLine($"Successful: {result.IsSuccessful}");

        foreach (var error in result.Errors)
        {
            Console.WriteLine($"Row {error.RowNumber}: {error.Message}");
            Log.Information("Row {RowNumber}: {Message}",
                error.RowNumber, error.Message);
        }
    }
}
