using System.Globalization;

namespace MasonLab.DataPort.Pdf;

/// <summary>Formats an <see cref="ExportDocument"/> for its PDF: typed cells in the culture, the totals, the row cap.</summary>
internal static class PdfReportComposer
{
    private static readonly string[] DateTimeFormats = ["yyyy'-'MM'-'dd HH':'mm':'ss", "yyyy'-'MM'-'dd HH':'mm':'ss'Z'"];

    public static PdfReportModel Compose(ExportDocument document, PdfReportHeading heading, PdfReportOptions options)
    {
        var culture = options.Culture ?? CultureInfo.CurrentCulture;
        var exported = document.Rows.Count;
        var capped = options.MaxRows is { } max && exported > max;
        var printed = capped ? document with { Rows = [.. document.Rows.Take(options.MaxRows!.Value)] } : document;
        var columns = printed.Columns
            .Select((column, index) => new PdfReportModel.Column(column.Name, IsFigure(printed.TypeOf(index))))
            .ToList();
        var rows = printed.Rows
            .Select(row => (IReadOnlyList<string>)[.. printed.Columns.Select((_, index) =>
                Cell(index < row.Count ? row[index] ?? string.Empty : string.Empty, printed.TypeOf(index), printed.Currency, culture))])
            .ToList();
        return new PdfReportModel(
            printed.Title,
            heading,
            columns,
            rows,
            printed.HasTotals ? Totals(printed, culture) : null,
            capped ? string.Format(culture, options.Text.Truncated, printed.Rows.Count, exported) : null,
            options.Text);
    }

    private static List<string> Totals(ExportDocument document, CultureInfo culture)
    {
        var label = document.TotalsLabelColumn();
        return [.. document.Columns.Select((_, index) => index == label ? document.TotalsLabel : TotalCell(document, index, culture))];
    }

    private static string TotalCell(ExportDocument document, int index, CultureInfo culture) =>
        document.TotalValue(index) is { } value
            ? Total(value, document.TotalOf(index), document.TypeOf(index), document.Currency, culture)
            : string.Empty;

    private static string Total(decimal value, ColumnTotal total, ColumnType type, string? currency, CultureInfo culture) =>
        (total, type) switch
        {
            (ColumnTotal.Count, _) => value.ToString("N0", culture),
            (_, ColumnType.Money) => Money(value, currency, culture),
            (ColumnTotal.Sum, _) => Figure(value, culture),
            _ => value.ToString("N2", culture),
        };

    private static string Cell(string text, ColumnType type, string? currency, CultureInfo culture)
    {
        switch (type)
        {
            case ColumnType.Number when TryNumber(text, out var number):
                return Figure(number, culture);
            case ColumnType.Money when TryNumber(text, out var amount):
                return Money(amount, currency, culture);
            case ColumnType.Date when DateOnly.TryParseExact(text, "yyyy'-'MM'-'dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day):
                return day.ToString("d", culture);
            case ColumnType.DateTime when DateTime.TryParseExact(text, DateTimeFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var instant):
                return $"{instant.ToString("d", culture)} {instant.ToString("t", culture)}";
            default:
                return text;
        }
    }

    // A whole number prints whole, as the Excel writer's format does; anything else keeps two decimals.
    private static string Figure(decimal number, CultureInfo culture) =>
        number.ToString(number == decimal.Truncate(number) ? "N0" : "N2", culture);

    private static string Money(decimal amount, string? currency, CultureInfo culture) =>
        currency is { Length: > 0 } ? $"{amount.ToString("N2", culture)} {currency}" : amount.ToString("N2", culture);

    private static bool TryNumber(string text, out decimal number) =>
        decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out number);

    private static bool IsFigure(ColumnType type) => type is ColumnType.Number or ColumnType.Money;
}
