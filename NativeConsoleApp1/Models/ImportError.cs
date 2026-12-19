namespace NativeConsoleApp1.Models;

/// <summary>
/// Represents an error encountered during the import process.
/// </summary>
/// <remarks>
/// This class is used to store details about errors that occur while processing 
/// data imports, such as the row number where the error occurred and a descriptive message.
/// </remarks>
public class ImportError
{
    public int RowNumber { get; set; }
    public string Message { get; set; } = null!;
}