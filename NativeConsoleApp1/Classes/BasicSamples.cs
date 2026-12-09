using Spectre.Console;
using SpectreConsoleHelperLibrary;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace NativeConsoleApp1.Classes;

public class BasicSamples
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
    /// Demonstrates the use of <see cref="int.TryParsePartial(string, NumberStyles, IFormatProvider, out int, out int)"/> 
    /// to parse a string into an integer while also determining the number of characters consumed during parsing.
    /// </summary>
    /// <remarks>
    /// This method showcases how to parse a string containing numeric and non-numeric characters 
    /// using the <c>TryParsePartial</c> method, which allows partial parsing of the input string.
    /// The method outputs the parsed integer value and the number of characters consumed during parsing.
    ///
    /// .NET 11 and later versions
    /// </remarks>
    public static void TryParsePartialDemo()
    {
        int.TryParsePartial(
            "32C",
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out int result,
            out int consumed);

        Console.WriteLine(result);
        Console.WriteLine(consumed);
    }


}
