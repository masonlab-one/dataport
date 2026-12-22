using ClosedXML.Excel;

namespace MasonLab.DataPort.Excel;

/// <summary>
/// Writes an export as an Excel workbook: one sheet named after the title, a bold frozen header with filters, typed
/// cells (a cell that does not parse as its column's type stays text), estimated column widths, and a bold totals row of
/// live <c>SUBTOTAL</c> formulas, so a filter keeps them right.
/// </summary>
public sealed class XlsxTableWriter : ITableWriter
{
    private const int MinimumWidth = 8;
    private const int MaximumWidth = 60;
    private const int WidthSampleRows = 200;

    /// <inheritdoc />
    public DataFormat Format => DataFormat.Xlsx;

    /// <inheritdoc />
    public void Write(ExportDocument document, Stream destination)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(destination);
        using var workbook = new XLWorkbook();
        var sheet = workbook.AddWorksheet(SheetNames.From(document.Title, "Export"));
        for (var column = 0; column < document.Columns.Count; column++)
        {
            var header = sheet.Cell(1, column + 1);
            XlsxCells.WriteText(header, document.Columns[column].Name);
            header.Style.Font.Bold = true;
        }

        for (var row = 0; row < document.Rows.Count; row++)
        {
            var cells = document.Rows[row];
            for (var column = 0; column < Math.Min(cells.Count, document.Columns.Count); column++)
            {
                XlsxCells.Write(sheet.Cell(row + 2, column + 1), cells[column], document.TypeOf(column), document.Currency);
            }
        }

        if (document.Columns.Count > 0)
        {
            sheet.SheetView.FreezeRows(1);
            sheet.Range(1, 1, document.Rows.Count + 1, document.Columns.Count).SetAutoFilter();
            for (var column = 0; column < document.Columns.Count; column++)
            {
                sheet.Column(column + 1).Width = Width(document, column);
            }
        }

        if (document.HasTotals)
        {
            WriteTotals(sheet, document);
            // ClosedXML stores no cached formula values, so the reader computes the totals when it opens the file.
            workbook.FullCalculationOnLoad = true;
        }

        workbook.SaveAs(destination);
    }

    // The footer sits outside the filter range, so SUBTOTAL skips the rows a filter hides; an empty export writes its value.
    private static void WriteTotals(IXLWorksheet sheet, ExportDocument document)
    {
        var footer = document.Rows.Count + 2;
        if (document.TotalsLabelColumn() is { } labelColumn)
        {
            XlsxCells.WriteText(sheet.Cell(footer, labelColumn + 1), document.TotalsLabel);
        }

        for (var column = 0; column < document.Columns.Count; column++)
        {
            var total = document.TotalOf(column);
            if (total == ColumnTotal.None)
            {
                continue;
            }

            var cell = sheet.Cell(footer, column + 1);
            if (document.Rows.Count > 0)
            {
                var letter = XLHelper.GetColumnLetterFromNumber(column + 1);
                cell.FormulaA1 = $"SUBTOTAL({SubtotalFunction(total)},{letter}2:{letter}{footer - 1})";
            }
            else if (document.TotalValue(column) is { } value)
            {
                cell.Value = value;
            }

            cell.Style.NumberFormat.Format = TotalFormat(document, column, total);
        }

        sheet.Range(footer, 1, footer, document.Columns.Count).Style.Font.Bold = true;
    }

    private static int SubtotalFunction(ColumnTotal total) => total switch
    {
        ColumnTotal.Count => 103,
        ColumnTotal.Average => 101,
        _ => 109,
    };

    // The column's own format: money keeps its currency, a sum of whole numbers stays whole, a count is whole.
    private static string TotalFormat(ExportDocument document, int column, ColumnTotal total) =>
        (total, document.TypeOf(column)) switch
        {
            (ColumnTotal.Count, _) => XlsxCells.WholeNumberFormat,
            (_, ColumnType.Money) => XlsxCells.MoneyFormat(document.Currency),
            (ColumnTotal.Sum, _) when document.TotalValue(column) is { } sum && sum == decimal.Truncate(sum) => XlsxCells.WholeNumberFormat,
            _ => XlsxCells.DecimalFormat,
        };

    private static double Width(ExportDocument document, int column)
    {
        var typed = document.TypeOf(column) switch
        {
            ColumnType.Date => 12,
            ColumnType.DateTime => 20,
            ColumnType.Boolean => 8,
            ColumnType.Money => 16,
            ColumnType.Number => 12,
            _ => 0,
        };
        var longest = document.Rows
            .Take(WidthSampleRows)
            .Select(row => column < row.Count ? row[column]?.Length ?? 0 : 0)
            .DefaultIfEmpty(0)
            .Max();
        // The filter button sits in the header cell, so it gets room for that too.
        var header = document.Columns[column].Name.Length + 4;
        var width = Math.Max(header, typed > 0 ? typed : longest + 2);
        return Math.Clamp(width, MinimumWidth, MaximumWidth);
    }
}
