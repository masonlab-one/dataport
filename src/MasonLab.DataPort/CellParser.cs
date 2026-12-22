using System.Globalization;

namespace MasonLab.DataPort;

/// <summary>
/// Parses the invariant text cells that readers return and documents hold, the way <see cref="ImportCheck"/> and the
/// typed writers do.
/// </summary>
public static class CellParser
{
    private static readonly string[] DateTimeFormats =
    [
        "yyyy'-'MM'-'dd HH':'mm':'ss",
        "yyyy'-'MM'-'dd HH':'mm':'ss'Z'",
        "yyyy'-'MM'-'dd'T'HH':'mm':'ss",
        "yyyy'-'MM'-'dd'T'HH':'mm':'ss'Z'",
        "yyyy'-'MM'-'dd HH':'mm",
    ];

    /// <summary>Parses an invariant number such as <c>12</c>, <c>-1234.50</c> or <c>1,234.5</c>.</summary>
    public static bool TryNumber(string? text, out decimal number) =>
        decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out number);

    /// <summary>Parses a <c>yyyy-MM-dd</c> day.</summary>
    public static bool TryDate(string? text, out DateOnly day) =>
        DateOnly.TryParseExact(text, "yyyy'-'MM'-'dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out day);

    /// <summary>Parses a <c>yyyy-MM-dd HH:mm:ss</c> time (a <c>T</c> or a trailing <c>Z</c> allowed, seconds optional).</summary>
    public static bool TryDateTime(string? text, out DateTime time) =>
        DateTime.TryParseExact(text, DateTimeFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out time);

    /// <summary>Parses <c>Yes</c>, <c>No</c>, <c>true</c>, <c>false</c>, <c>1</c> or <c>0</c>, in any case.</summary>
    public static bool TryBoolean(string? text, out bool flag)
    {
        var value = text?.Trim();
        flag = Is(value, "yes") || Is(value, "true") || value == "1";
        return flag || Is(value, "no") || Is(value, "false") || value == "0";
    }

    /// <summary>Whether <paramref name="text"/> parses as <paramref name="type"/>; any text is <see cref="ColumnType.Text"/>.</summary>
    public static bool Fits(string? text, ColumnType type) => type switch
    {
        ColumnType.Number or ColumnType.Money => TryNumber(text, out _),
        ColumnType.Date => TryDate(text, out _),
        ColumnType.DateTime => TryDateTime(text, out _),
        ColumnType.Boolean => TryBoolean(text, out _),
        _ => true,
    };

    private static bool Is(string? value, string expected) => string.Equals(value, expected, StringComparison.OrdinalIgnoreCase);
}
