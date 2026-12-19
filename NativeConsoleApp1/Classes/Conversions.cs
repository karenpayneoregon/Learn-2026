using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace NativeConsoleApp1.Classes
{
    internal class Conversions
    {
        /// <summary>
        /// Converts the specified string representation of a date and time to its <see cref="DateTime"/> equivalent.
        /// </summary>
        /// <param name="sender">The string representation of the date and time to convert. The expected format is "M/d/yyyy h:mm:ss tt".</param>
        /// <returns>
        /// A <see cref="DateTime"/> object if the conversion is successful; otherwise, <c>null</c>.
        /// </returns>
        public static DateTime? ConvertToDateTime(string sender) =>
            DateTime.TryParseExact(
                sender,
                "M/d/yyyy h:mm:ss tt",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var result)
                ? result
                : null;
    }
}
