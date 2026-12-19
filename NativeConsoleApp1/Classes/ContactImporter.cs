using FluentValidation;
using Microsoft.VisualBasic.FileIO;  // For TextFieldParser
using NativeConsoleApp1.Models;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace NativeConsoleApp1.Classes;

public class ContactImporter(IValidator<Contact> validator)
{
    /// <summary>
    /// Validates and imports contact records from a specified CSV file.
    /// </summary>
    /// <param name="fileName">
    /// The path to the CSV file containing contact records.
    /// </param>
    /// <returns>
    /// An <see cref="ImportResult{Contact}"/> object containing the successfully imported
    /// contacts and any errors encountered during the import process.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="fileName"/> is null, empty, or consists only of white-space characters.
    /// </exception>
    /// <exception cref="InvalidDataException">
    /// Thrown when the CSV file contains invalid column headers.
    /// </exception>
    /// <remarks>
    /// The method reads the CSV file, validates each record using FluentValidation, and checks for duplicate identifiers.
    /// Records with validation errors or malformed data are added to the error list in the result.
    /// </remarks>
    public ImportResult<Contact> Import(string fileName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        ImportResult<Contact> result = new();
        HashSet<int> identifiers = [];

        // Use TextFieldParser to read the CSV file. VB.NET
        using TextFieldParser parser = new(fileName);

        parser.TextFieldType = FieldType.Delimited;
        parser.SetDelimiters(",");
        parser.HasFieldsEnclosedInQuotes = true;
        parser.TrimWhiteSpace = true;

        string[] expectedHeaders =
        [
            "Id",
            "FirstName",
            "LastName",
            "Phone",
            "Email",
            "BirthDate"
        ];

        string[]? headers = parser.ReadFields();

        if (headers is null || !headers.SequenceEqual(expectedHeaders, StringComparer.OrdinalIgnoreCase))
        {
            throw new InvalidDataException("Invalid CSV column headers.");
        }

        while (!parser.EndOfData)
        {
            var rowNumber = (int)parser.LineNumber;

            try
            {
                var fields = parser.ReadFields();

                if (fields is null || fields.Length != 6)
                {
                    AddError(result, rowNumber, "Invalid column count.");
                    continue;
                }

                if (!int.TryParse(fields[0], out var id))
                {
                    AddError(result, rowNumber, "Invalid Id.");
                    continue;
                }

                if (!DateTime.TryParseExact(
                        fields[5],
                        "M/d/yyyy h:mm:ss tt",
                        CultureInfo.GetCultureInfo("en-US"),
                        DateTimeStyles.None,
                        out var birthDate))
                {
                    AddError(result, rowNumber, "Invalid BirthDate.");
                    continue;
                }

                Contact contact = new()
                {
                    Id = id,
                    FirstName = fields[1],
                    LastName = fields[2],
                    Phone = fields[3],
                    Email = fields[4],
                    BirthDate = birthDate
                };

                // Perform FluentValidation validation.
                var validationResult = validator.Validate(contact);
                List<string> errors = [.. validationResult.Errors.Select(error => error.ErrorMessage)
                ];

                // Check for duplicate identifiers.
                if (identifiers.Contains(contact.Id))
                {
                    errors.Add($"Duplicate Id: {contact.Id}");
                }

                if (errors.Count > 0)
                {
                    AddError(result, rowNumber, string.Join("; ", errors));
                    continue;
                }

                identifiers.Add(contact.Id);
                result.Records.Add(contact);
            }
            catch (MalformedLineException ex)
            {
                AddError(result, rowNumber, ex.Message);
            }
        }

        return result;
    }

    /// <summary>
    /// Adds an import error to the result.
    /// </summary>
    private static void AddError(ImportResult<Contact> result, int rowNumber, string message)
    {
        result.Errors.Add(new ImportError
        {
            RowNumber = rowNumber,
            Message = message
        });
    }
}