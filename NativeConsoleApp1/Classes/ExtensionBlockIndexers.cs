using ConsoleConfigurationLibrary.Models;
using NativeConsoleApp1.Models;
using Spectre.Console;
using SpectreConsoleHelperLibrary;
using System.Text.Json;

namespace NativeConsoleApp1.Classes;

internal class ExtensionBlockIndexers
{
    public static void Demo()
    {
        var numbers = new List<int> { 10, 20, 30, 40, 50 };
        // Using the extension method to access elements by index
        Console.WriteLine($"Element at index 2: {numbers[2]}"); // Output: Element at index 2: 30
        // Using the Count property from the extension method
        Console.WriteLine($"Total elements: {numbers.Count}"); // Output: Total elements: 5

        var connectionString = IndexerGetConnectionString();

        AnsiConsole.MarkupLine($"[green]Connection String:[/] [yellow]{connectionString}[/]");
    }

    private static string IndexerGetConnectionString()
    {

        SpectreConsoleHelpers.PrintPink();

        using var document = JsonDocument.Parse(File.ReadAllText("appsettings.json"));

        var connectionString = document.RootElement
            .GetProperty(nameof(AppSettings.ConnectionStrings))
            .GetProperty(nameof(ConnectionStrings.MainConnection))
            .GetString()!;

        return connectionString;
    }
}