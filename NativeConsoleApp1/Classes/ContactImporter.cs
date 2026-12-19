using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Microsoft.VisualBasic.FileIO;  // For TextFieldParser
using NativeConsoleApp1.Models;

namespace NativeConsoleApp1.Classes;

public class ContactImporter
{

    /// <summary>
    /// Imports contacts from a CSV file and validates the data.
    /// </summary>
    /// <param name="fileName">The path to the CSV file containing contact data.</param>
    /// <returns>
    /// An <see cref="ImportResult{Contact}"/> containing the successfully imported contacts 
    /// and any errors encountered during the import process.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="fileName"/> is null, empty, or consists only of white-space characters.
    /// </exception>
    /// <exception cref="InvalidDataException">
    /// Thrown when the CSV file has invalid column headers or other structural issues.
    /// </exception>
    public ImportResult<Contact> Import(string fileName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        ImportResult<Contact> result = new();
        HashSet<int> identifiers = [];

        using TextFieldParser parser = new(fileName);

        parser.TextFieldType = FieldType.Delimited;
        parser.SetDelimiters(",");
        parser.HasFieldsEnclosedInQuotes = true;
        parser.TrimWhiteSpace = true;

        // Read and validate column headers.
        string[] expectedHeaders =
        [
            "Id",
            "FirstName",
            "LastName",
            "Phone",
            "Email",
            "BirthDate"
        ];

        var headers = parser.ReadFields();

        if (headers is null || !headers.SequenceEqual(expectedHeaders, StringComparer.OrdinalIgnoreCase))        {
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

                var errors = Validate(contact);

                if (identifiers.Contains(contact.Id))
                {
                    errors.Add($"Duplicate Id: {contact.Id}");
                }

                if (errors.Count > 0)
                {
                    AddError(result, rowNumber,
                        string.Join("; ", errors));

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
    /// Validates contact properties and business rules.
    /// </summary>
    private static List<string> Validate(Contact contact)
    {
        ValidationContext context = new(contact);
        List<ValidationResult> validationResults = [];

        Validator.TryValidateObject(
            contact,
            context,
            validationResults,
            validateAllProperties: true);

        var errors = validationResults
            .Select(item => item.ErrorMessage!)
            .ToList();

        if (contact.BirthDate == DateTime.MinValue)
        {
            errors.Add("BirthDate is required.");
        }
        else if (contact.BirthDate.Date > DateTime.Today)
        {
            errors.Add("BirthDate cannot be in the future.");
        }

        return errors;
    }


    /// <summary>
    /// Adds an error to the import result with the specified row number and error message.
    /// </summary>
    /// <param name="result">The import result to which the error will be added.</param>
    /// <param name="rowNumber">The row number in the CSV file where the error occurred.</param>
    /// <param name="message">The error message describing the issue.</param>
    private static void AddError(ImportResult<Contact> result, int rowNumber, string message)
    {
        result.Errors.Add(new ImportError
        {
            RowNumber = rowNumber,
            Message = message
        });
    }
}