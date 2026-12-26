using Spectre.Console;
using SpectreConsoleHelperLibrary; // For SpectreConsoleHelpers
using System.Text.RegularExpressions;

namespace NativeConsoleApp1.Classes;

internal partial class RegularExpressionDemos
{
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
}

