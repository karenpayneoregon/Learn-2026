using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using WinFormsCodeSamplesApp1.Classes;

namespace WinFormsCodeSamplesApp1;

internal static class Program
{
    /// <summary>
    /// The main entry point for the application.
    /// </summary>
    /// <remarks>
    /// This method initializes the application configuration, sets the system color mode, 
    /// and starts the main application form. It also handles system visual settings changes 
    /// to update the application appearance dynamically.
    /// </remarks>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();

        // Can set the color mode to Classic, Light, or Dark. The default is Classic.
        Application.SetColorMode(Configuration.GetColorMode());

        Application.SystemVisualSettingsChanged += (sender, e) =>
        {
            if ((e.Changed & SystemVisualSettingsCategories.AccentColor) == 0) return;
            Color accent = e.NewSettings.AccentColor;

        };

        Application.Run(new MainForm());
            
    }


}