using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace WinFormsCodeSamplesApp1.Classes;

/// <summary>
/// Provides methods for managing and retrieving application configuration settings.
/// </summary>
/// <remarks>
/// This class interacts with the application's configuration file ("appsettings.json") to
/// read and update settings, such as the system color mode. It ensures that the configuration
/// values are valid and provides default values when necessary.
/// </remarks>
public class Configuration
{
    /// <summary>
    /// Retrieves the system color mode configuration from the application settings.
    /// </summary>
    /// <returns>
    /// A <see cref="SystemColorMode"/> value representing the configured color mode.
    /// If the configuration is invalid or missing, the default value <see cref="SystemColorMode.Classic"/> is returned.
    /// </returns>
    /// <remarks>
    /// The method reads the "SystemColorMode" property from the "appsettings.json" file under the "Configuration" section.
    /// It ensures the value is a valid <see cref="SystemColorMode"/> enumeration.
    /// </remarks>
    public static SystemColorMode GetColorMode()
    {
        using var document = JsonDocument.Parse(File.ReadAllText("appsettings.json"));

        var value = document.RootElement
            .GetProperty("Configuration")
            .GetProperty("SystemColorMode")
            .GetString();

        return Enum.TryParse<SystemColorMode>(value, true, out var mode)
               && Enum.IsDefined(mode)
            ? mode
            : SystemColorMode.Classic;
    }

    public static void SetColorMode(SystemColorMode mode)
    {
        const string path = "appsettings.json";

        var root = JsonNode.Parse(File.ReadAllText(path))!;

        root["Configuration"]!["SystemColorMode"] = mode.ToString();

        File.WriteAllText(path, root.ToJsonString(new JsonSerializerOptions
        {
            WriteIndented = true
        }));
    }
}