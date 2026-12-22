using ClosedXML.Excel;

namespace MasonLab.DataPort.Excel;

/// <summary>Writes invariant text cells as typed Excel values, and formula-like text as inert text.</summary>
public static class XlsxCells
{
    /// <summary>The number format of a whole number.</summary>
    public const string WholeNumberFormat = "#,##0";

    /// <summary>The number format of a decimal number.</summary>
    public const string DecimalFormat = "#,##0.00";

    /// <summary>The number format of a date.</summary>
    public const string DateFormat = "yyyy-mm-dd";

    /// <summary>The number format of a date and time.</summary>
    public const string DateTimeFormat = "yyyy-mm-dd hh:mm:ss";

    /// <summary>The number format of an amount, with its currency code when given.</summary>
    public static string MoneyFormat(string? currency) =>
        currency is { Length: > 0 } ? $"#,##0.00 \"{currency}\";-#,##0.00 \"{currency}\"" : DecimalFormat;

    /// <summary>
    /// Writes <paramref name="text"/> as <paramref name="type"/>: a number, amount, date, time or boolean when it parses
    /// (see <see cref="CellParser"/>), otherwise as text, so no value is lost.
    /// </summary>
    public static void Write(IXLCell cell, string? text, ColumnType type, string? currency = null)
    {
        ArgumentNullException.ThrowIfNull(cell);
        text ??= string.Empty;
        switch (type)
        {
            case ColumnType.Number when CellParser.TryNumber(text, out var number):
                cell.Value = number;
                cell.Style.NumberFormat.Format = number == decimal.Truncate(number) ? WholeNumberFormat : DecimalFormat;
                break;
            case ColumnType.Money when CellParser.TryNumber(text, out var amount):
                cell.Value = amount;
                cell.Style.NumberFormat.Format = MoneyFormat(currency);
                break;
            case ColumnType.Date when CellParser.TryDate(text, out var day):
                cell.Value = day.ToDateTime(TimeOnly.MinValue);
                cell.Style.NumberFormat.Format = DateFormat;
                break;
            case ColumnType.DateTime when CellParser.TryDateTime(text, out var time):
                cell.Value = time;
                cell.Style.NumberFormat.Format = DateTimeFormat;
                break;
            case ColumnType.Boolean when CellParser.TryBoolean(text, out var flag):
                cell.Value = flag;
                break;
            default:
                WriteText(cell, text);
                break;
        }
    }

    /// <summary>
    /// Writes <paramref name="text"/> as a text cell. A string cell is never run as a formula; text that starts like one
    /// also gets the quote prefix, so it shows as typed and stays text if edited (CWE-1236).
    /// </summary>
    public static void WriteText(IXLCell cell, string? text)
    {
        ArgumentNullException.ThrowIfNull(cell);
        text ??= string.Empty;
        cell.Value = text;
        if (text.Length > 0 && FormulaGuard.Starters.Contains(text[0]))
        {
            cell.Style.IncludeQuotePrefix = true;
        }
    }
}
