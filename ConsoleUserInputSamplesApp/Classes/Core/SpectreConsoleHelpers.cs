using Spectre.Console;
using Spectre.Console.Json;
using System.Runtime.CompilerServices;
using System.Text;

namespace ConsoleUserInputSamplesApp.Classes.Core
{
    public static class SpectreConsoleHelpers
    {
        /// <summary>
        /// Sets and displays a styled window title in the console using Spectre.Console.
        /// </summary>
        /// <param name="alignment">The alignment of the title within the console.</param>
        /// <param name="text">
        /// The title text to display. Defaults to "Home screen" if no value is provided.
        /// </param>
        /// <remarks>
        /// This method uses a custom <see cref="Pill"/> element with the <see cref="PillType.Info"/> style
        /// to render the title in a visually appealing format.
        /// </remarks>
        public static void WindowTitle(Justify alignment, string text = "Home screen")
        {
            WriteAligned(new Table()
                .Border(TableBorder.None)
                .AddColumn("")
                .AddRow(new Pill(text, PillType.Info)), alignment);
        }

        /// <summary>
        /// Displays an informational pill-shaped UI element in the console.
        /// </summary>
        /// <param name="alignment">
        /// Specifies the alignment of the pill within the console. 
        /// </param>
        /// <param name="text">
        /// The text to display inside the informational pill. Defaults to "Information" if not specified.
        /// </param>
        /// <remarks>
        /// This method uses the <see cref="Pill"/> class with the <see cref="PillType.Info"/> type
        /// to render a blue informational pill in the console. The pill is displayed within a centered
        /// table layout using Spectre.Console.
        /// </remarks>
        public static void InfoPill(Justify alignment, string text = "Information")
        {
            WriteAligned(new Table()
                .Border(TableBorder.None)
                .AddColumn("")
                .AddRow(new Pill(text, PillType.Info)), alignment);
        }

        /// <summary>
        /// Displays a success pill in the console with the specified alignment and text.
        /// </summary>
        /// <param name="alignment">The alignment of the pill within the console output.</param>
        /// <param name="text">The text to display inside the success pill. Defaults to "Success".</param>
        /// <remarks>
        /// This method uses the <see cref="Pill"/> class with a <see cref="PillType.Success"/> style
        /// to render a visually styled success indicator in the console.
        /// </remarks>
        public static void SuccessPill(Justify alignment, string text = "Success")
        {
            WriteAligned(new Table()
                .Border(TableBorder.None)
                .AddColumn("")
                .AddRow(new Pill(text, PillType.Success)), alignment);
        }
        /// <summary>
        /// Displays an error pill-shaped UI element in the console with the specified alignment and text.
        /// </summary>
        /// <param name="alignment">
        /// The alignment of the error pill within the console. 
        /// </param>
        /// <param name="text">
        /// The text to display inside the error pill. Defaults to "Error occurred" if not specified.
        /// </param>
        /// <remarks>
        /// This method renders a red pill-shaped UI element using the <see cref="Pill"/> class with 
        /// <see cref="PillType.Error"/> to indicate an error message.
        /// </remarks>
        public static void ErrorPill(Justify alignment, string text = "Error occurred")
        {
            WriteAligned(new Table()
                .Border(TableBorder.None)
                .AddColumn("")
                .AddRow(new Pill(text, PillType.Error)), alignment);
        }

        /// <summary>
        /// Displays an error pill in the console with a specified alignment, text, and exception details.
        /// </summary>
        /// <param name="alignment">The alignment of the pill within the console output.</param>
        /// <param name="text">The text to display inside the error pill.</param>
        /// <param name="exception">The exception whose message will be displayed alongside the error pill.</param>
        /// <remarks>
        /// This method renders a styled error pill along with the exception message using Spectre.Console.
        /// The pill is styled based on the <see cref="PillType.Error"/> type.
        /// </remarks>
        public static void ErrorPill(Justify alignment, string text, Exception exception)
        {
            WriteAligned(new Table()
                .Border(TableBorder.None)
                .AddColumn("")
                .AddColumn("")
                .AddRow(new Pill(text, PillType.Error),
                    new Text(exception.Message)), alignment);
        }

        /// <summary>
        /// Displays a warning pill-shaped UI element in the console with the specified alignment and text.
        /// </summary>
        /// <param name="alignment">The alignment of the warning pill within the console layout.</param>
        /// <param name="text">The text to display inside the warning pill. Defaults to "Warning".</param>
        /// <remarks>
        /// The warning pill is rendered using the <see cref="Pill"/> class with a <see cref="PillType.Warning"/> style.
        /// It is displayed within a centered table layout using Spectre.Console.
        /// </remarks>
        public static void WarningPill(Justify alignment, string text = "Warning")
        {
            WriteAligned(new Table()
                .Border(TableBorder.None)
                .AddColumn("")
                .AddRow(new Pill(text, PillType.Warning)), alignment);
        }

        /// <summary>
        /// Displays a pink pill-shaped UI element in the console with the specified text and alignment.
        /// </summary>
        /// <param name="alignment">The alignment of the pill within the console output.</param>
        /// <param name="text">The text to display inside the pink pill. Defaults to "Pink".</param>
        /// <remarks>
        /// This method utilizes the <see cref="Pill"/> class with a <see cref="PillType.Pink"/> style
        /// and renders it using Spectre.Console.
        /// </remarks>
        public static void PinkPill(Justify alignment, string text = "Pink")
        {
            WriteAligned(new Table()
                .Border(TableBorder.None)
                .AddColumn("")
                .AddRow(new Pill(text, PillType.Pink)), alignment);
        }
        /// <summary>
        /// Displays a prompt in the console indicating that the user can press any key to exit.
        /// </summary>
        /// <remarks>
        /// This method hides the cursor, adds a blank line for spacing, and renders a centered table
        /// with a message using Spectre.Console. It waits for the user to press any key before continuing.
        /// </remarks>
        public static void ExitPrompt(Justify alignment = Justify.Center)
        {
            Console.CursorVisible = false;
            Console.WriteLine();

            WriteAligned(new Table()
                    .Border(TableBorder.None)
                    .AddColumn("")
                    .AddRow(new Pill("Press ENTER to exit...", PillType.Info)),
                alignment);

            Console.ReadLine();
        }


        /// <summary>
        /// Displays a standard exit prompt in the console, instructing the user to press ENTER to exit.
        /// </summary>
        /// <remarks>
        /// This method hides the cursor, adds a blank line for spacing, and uses Spectre.Console markup
        /// to display a styled message prompting the user to press ENTER to exit the application.
        /// </remarks>
        public static void ExitPromptStandard()
        {
            Console.CursorVisible = false;
            Console.WriteLine();

            AnsiConsole.MarkupLine("[yellow]Press[/] [cyan]ENTER[/] [yellow]to exit[/]");

            Console.ReadLine();
        }

        /// <summary>
        /// Configures the console's input and output encoding to use UTF-8.
        /// </summary>
        /// <remarks>
        /// This method sets the console's output encoding to UTF-8 without emitting a BOM (Byte Order Mark),
        /// and the input encoding to UTF-8.
        /// </remarks>
        public static void SetEncoding()
        {
            Console.OutputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
            Console.InputEncoding = Encoding.UTF8;
        }


        public static void PrintCyan([CallerMemberName] string? methodName = null)
        {
            AnsiConsole.MarkupLine($"[cyan]{methodName}[/]");
            Console.WriteLine();
        }


        /// <summary>
        /// Prints a formatted message to the console in pink color, including the project name, file name, and method name.
        /// </summary>
        /// <param name="filePath">
        /// The file path of the caller. This parameter is automatically populated by the compiler.
        /// </param>
        /// <param name="methodName">
        /// The name of the calling method. This parameter is automatically populated by the compiler.
        /// </param>
        public static void PrintPink([CallerFilePath] string? filePath = null, [CallerMemberName] string? methodName = null)
        {

            // Get file and project name
            var fileName = Path.GetFileNameWithoutExtension(filePath);
            var projectName = Utilities.GetProjectName(filePath);

            Console.WriteLine();
            AnsiConsole.MarkupLine($"[Pink1]{projectName}[/][yellow bold].[/][Pink1]" +
                                   $"{fileName}[/][yellow bold].[/][Pink1]{methodName}[/]");

            Console.WriteLine();
        }

        /// <summary>
        /// Displays a styled panel in the console with a specified header and message.
        /// </summary>
        /// <param name="header">
        /// The text to display as the panel's header. This is styled with a yellow color.
        /// </param>
        /// <param name="message">
        /// The content to display inside the panel.
        /// </param>
        /// <remarks>
        /// The panel is rendered with a rounded border, custom padding, and a Cornsilk1 border color.
        /// The panel is centered within the console using Spectre.Console.
        /// </remarks>
        public static void PanelDisplay(string header, string message)
        {
            var panel = new Panel($"{message}")
                .Header($"[yellow]{header}[/]", Justify.Center)
                .RoundedBorder()
                .Padding(1, 1)
                .BorderColor(Color.Cornsilk1);

            AnsiConsole.Write(Align.Center(panel));
        }

        /// <summary>
        /// Gets the exception settings style used for rendering exceptions in the console.
        /// </summary>
        /// <value>
        /// An <see cref="ExceptionSettings"/> object that defines the formatting and styling
        /// for exceptions, including colors for exception details such as the message, method,
        /// path, and line number.
        /// </value>
        /// <remarks>
        /// This property is used to customize the appearance of exceptions displayed in the console
        /// using Spectre.Console. It applies specific styles to various exception components, such as:
        /// <list type="bullet">
        /// <item><description><see cref="ExceptionStyle.Exception"/>: Styled in grey.</description></item>
        /// <item><description><see cref="ExceptionStyle.Message"/>: Styled in white.</description></item>
        /// <item><description><see cref="ExceptionStyle.Method"/>: Styled in red.</description></item>
        /// <item><description><see cref="ExceptionStyle.Path"/>: Styled in yellow.</description></item>
        /// <item><description><see cref="ExceptionStyle.LineNumber"/>: Styled in pink.</description></item>
        /// </list>
        /// </remarks>
        public static ExceptionSettings ExceptionSettingsStyle => new ExceptionSettings
        {
            Format = ExceptionFormats.ShortenEverything,
            Style = new ExceptionStyle
            {
                Exception = new Style(Color.Grey),
                Message = new Style(Color.White),
                Method = new Style(Color.Red),
                Path = new Style(Color.Yellow),
                LineNumber = new Style(Color.Pink1),
            }
        };

        /// <summary>
        /// Spectre.Console  Add [ to [ and ] to ] so Children[0].Name changes to Children[[0]].Name
        /// </summary>
        /// <param name="sender"></param>
        /// <returns></returns>
        public static string ConsoleEscape(this string sender)
            => Markup.Escape(sender);

        /// <summary>
        /// Spectre.Console Removes markup from the specified string.
        /// </summary>
        /// <param name="sender"></param>
        /// <returns></returns>
        public static string ConsoleRemove(this string sender)
            => Markup.Remove(sender);

        /// <summary>
        /// Writes a JSON string to the console with syntax highlighting using Spectre.Console.
        /// </summary>
        /// <param name="json">The JSON string to be displayed in the console.</param>
        /// <remarks>
        /// This method uses the <see cref="JsonText"/> class to render the JSON string with customizable
        /// colors for braces, brackets, colons, commas, strings, numbers, booleans, members, and null values.
        ///
        /// Using this method keeps output colors consistent across different JSON outputs.
        /// </remarks>
        public static void WriteJson(string json)
        {

            var jsonText = new JsonText(json)
                .BracesColor(Color.Red)
                .BracketColor(Color.Green)
                .ColonColor(Color.White)
                .CommaColor(Color.Cyan1)
                //.StringColor(Color.White)
                .StringStyle(new Style(Color.White, decoration: Decoration.Italic))
                .NumberColor(Color.White)
                .BooleanColor(Color.Red)
                .MemberColor(Color.Yellow)
                .NullColor(Color.Green);

            AnsiConsole.Write(jsonText);

        }

        /// <summary>
        /// Writes an empty line to the console output for pills.
        /// </summary>
        /// <remarks>
        /// This method outputs a single newline character to the console, effectively creating
        /// a blank line in the console output. It can be used to improve readability or separate
        /// sections of output.
        /// </remarks>
        public static void EmptyLine()
        {
            Console.WriteLine("\n");
        }

        /// <summary>
        /// Writes a <see cref="Table"/> to the console with the specified alignment.
        /// </summary>
        /// <param name="table">The <see cref="Table"/> to be written to the console.</param>
        /// <param name="alignment">The alignment to apply when rendering the table. 
        /// Must be one of the values defined in <see cref="Justify"/>.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when the specified <paramref name="alignment"/> is not a valid <see cref="Justify"/> value.
        /// </exception>
        private static void WriteAligned(Table table, Justify alignment)
        {
            AnsiConsole.Write(alignment switch
            {
                Justify.Left => Align.Left(table),
                Justify.Right => Align.Right(table),
                Justify.Center => Align.Center(table),
                _ => throw new ArgumentOutOfRangeException(nameof(alignment))
            });
        }
    }
}