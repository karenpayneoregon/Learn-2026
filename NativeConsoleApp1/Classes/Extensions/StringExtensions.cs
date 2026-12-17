using System.Globalization;

namespace NativeConsoleApp1.Classes.Extensions;

/// <summary>
/// Provides extension methods for working with strings.
/// </summary>
public static class StringExtensions
{
    extension(string? source)
    {
        /// <summary>
        /// Capitalizes the first letter of the string while converting the rest of the string to lowercase.
        /// </summary>
        /// <returns>
        /// A new string with the first letter capitalized and the remaining characters in lowercase,
        /// or <c>null</c> if the source string is <c>null</c>, or the original string if it is empty or consists only of whitespace.
        /// </returns>
        public string? CapitalizeFirstLetter()
            => string.IsNullOrWhiteSpace(source) ?
                source : char.ToUpper(source[0], 
                    CultureInfo.CurrentCulture) + source.AsSpan(1).ToString().ToLower();
    }
}