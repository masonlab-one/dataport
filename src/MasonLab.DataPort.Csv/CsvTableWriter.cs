namespace MasonLab.DataPort.Csv;

/// <summary>
/// Writes an export as CSV: UTF-8 with a BOM, so Excel opens non-ASCII text correctly, a header line and one line per
/// row. A cell a spreadsheet would run as a formula is prefixed with <c>'</c> and quoted (CWE-1236); a negative number
/// stays a number. Column types and totals do not apply: CSV stays plain text a machine reads line by line.
/// </summary>
public sealed class CsvTableWriter : ITableWriter
{
    /// <inheritdoc />
    public DataFormat Format => DataFormat.Csv;

    /// <inheritdoc />
    public void Write(ExportDocument document, Stream destination)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(destination);
        CsvLines.Write(destination, document.Columns.Select(column => column.Name).ToList(), document.Rows);
    }
}
