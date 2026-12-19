namespace NativeConsoleApp1.Models;

/// <summary>
/// Represents the result of an import operation, including successfully imported records
/// and any errors encountered during the process.
/// </summary>
/// <typeparam name="T">
/// The type of the records being imported.
/// </typeparam>
/// <remarks>
/// This class provides properties to access the imported records, errors, and summary
/// information such as the count of successful and failed imports. It also indicates
/// whether the import operation was entirely successful.
/// </remarks>
public class ImportResult<T>
{
    public List<T> Records { get; } = [];

    public List<ImportError> Errors { get; } = [];
    public int SuccessCount => Records.Count;
    public int ErrorCount => Errors.Count;
    public bool IsSuccessful => Errors.Count == 0;
}