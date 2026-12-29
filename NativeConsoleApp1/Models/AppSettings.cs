using ConsoleConfigurationLibrary.Models;

namespace NativeConsoleApp1.Models;

/// <summary>
/// Represents application configuration settings.
/// </summary>
public class AppSettings
{
    public required ConnectionStrings ConnectionStrings { get; set; }
}