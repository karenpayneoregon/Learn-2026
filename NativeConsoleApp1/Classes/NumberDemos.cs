using Serilog;
using Spectre.Console;
using SpectreConsoleHelperLibrary; // For SpectreConsoleHelpers
using System.Globalization;

namespace NativeConsoleApp1.Classes;

internal class NumberDemos
{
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
                      16A
                      Line 2
                      342R
                      """;
        var lines = text.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        foreach (var (index, line) in lines.Index())
        {
            if (int.TryParsePartial(line, NumberStyles.Number, CultureInfo.InvariantCulture, out int result, out int consumed))
            {
                var remaining = line.Substring(consumed);
                AnsiConsole.MarkupLine($"{index,-4}Line: [yellow]{result}[/] [green]{remaining}[/]");
                Log.Information("Line {Index}: {Line}", index, line);
            }
            else
            {
                AnsiConsole.MarkupLine($"{index,-4}Line: [red]{line}[/]");
                Log.Warning("Line {Index}: {Line} could not be parsed as an integer.", index, line);

            }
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
}