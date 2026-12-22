namespace WinFormsCodeSamplesApp1;

public static class DateTimeExtensions
{       
    /// <summary>
    /// Converts a <see cref="DateTime"/> instance to a <see cref="DateOnly"/> instance.
    /// </summary>
    /// <param name="dateTime">The <see cref="DateTime"/> value to convert.</param>
    /// <returns>A <see cref="DateOnly"/> instance representing the date component of the provided <paramref name="dateTime"/>.</returns>
    public static DateOnly ToDateOnly(this DateTime dateTime) => DateOnly.FromDateTime(dateTime);
}