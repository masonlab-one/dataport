using System.Globalization;

namespace MasonLab.DataPort;

/// <summary>
/// A table to export: a title, typed columns and rows of invariant text cells, so one writer per format serves every
/// export. A null cell is an empty one.
/// </summary>
/// <param name="Title">The sheet name in Excel, and the title a report prints.</param>
/// <param name="Columns">The columns, in order.</param>
/// <param name="Rows">The rows; each holds one cell per column, by position.</param>
public sealed record ExportDocument(
    string Title,
    IReadOnlyList<ExportColumn> Columns,
    IReadOnlyList<IReadOnlyList<string?>> Rows)
{
    /// <summary>The text the totals row starts with, in its first column without a total. Defaults to <c>Total</c>.</summary>
    public string TotalsLabel { get; init; } = "Total";

    /// <summary>The ISO 4217 code that <see cref="ColumnType.Money"/> columns are shown in; null shows plain amounts.</summary>
    public string? Currency { get; init; }

    /// <summary>Whether a typed format writes a totals row: some column has a total that applies to its type.</summary>
    public bool HasTotals => Enumerable.Range(0, Columns.Count).Any(column => TotalOf(column) != ColumnTotal.None);

    /// <summary>The type of the column at <paramref name="index"/>.</summary>
    public ColumnType TypeOf(int index) => index >= 0 && index < Columns.Count ? Columns[index].Type : ColumnType.Text;

    /// <summary>
    /// The footer of the column at <paramref name="index"/>; a Sum or Average on a column that is not a number or an
    /// amount is none.
    /// </summary>
    public ColumnTotal TotalOf(int index)
    {
        var total = index >= 0 && index < Columns.Count ? Columns[index].Total : ColumnTotal.None;
        return total is ColumnTotal.Sum or ColumnTotal.Average && !IsNumeric(TypeOf(index)) ? ColumnTotal.None : total;
    }

    /// <summary>
    /// The footer value of the column at <paramref name="index"/> over every row: the cells that parse as invariant
    /// numbers for Sum and Average (null with none), the non-empty cells for Count; null for a column without a total.
    /// </summary>
    public decimal? TotalValue(int index)
    {
        var total = TotalOf(index);
        var cells = Rows.Select(row => index < row.Count ? row[index] : null);
        if (total == ColumnTotal.Count)
        {
            return cells.Count(cell => !string.IsNullOrEmpty(cell));
        }

        var numbers = cells
            .Select(cell => decimal.TryParse(cell, NumberStyles.Number, CultureInfo.InvariantCulture, out var number) ? number : (decimal?)null)
            .OfType<decimal>()
            .ToList();
        return total switch
        {
            ColumnTotal.Sum => numbers.Sum(),
            ColumnTotal.Average when numbers.Count > 0 => numbers.Average(),
            _ => null,
        };
    }

    /// <summary>The column the totals row's label sits in: the first one without a total, or null when every column has one.</summary>
    public int? TotalsLabelColumn()
    {
        for (var column = 0; column < Columns.Count; column++)
        {
            if (TotalOf(column) == ColumnTotal.None)
            {
                return column;
            }
        }

        return null;
    }

    private static bool IsNumeric(ColumnType type) => type is ColumnType.Number or ColumnType.Money;
}
