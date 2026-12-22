namespace MasonLab.DataPort.Csv;

/// <summary>
/// Writes a CSV import template: the header and, when the template asks for it, one example row. Computed columns are
/// left out, since a CSV file holds no formulas; dropdowns, notes and type checks need the Excel template.
/// </summary>
public sealed class CsvTemplateWriter : ITemplateWriter
{
    /// <inheritdoc />
    public DataFormat Format => DataFormat.Csv;

    /// <inheritdoc />
    public void Write(ImportTemplate importTemplate, Stream destination)
    {
        ArgumentNullException.ThrowIfNull(importTemplate);
        ArgumentNullException.ThrowIfNull(destination);
        var columns = importTemplate.Columns.Where(column => !column.IsComputed).ToList();
        IReadOnlyList<IReadOnlyList<string?>> rows = importTemplate.IncludeExample ? [[.. columns.Select(column => column.Example)]] : [];
        CsvLines.Write(destination, [.. columns.Select(column => column.Name)], rows);
    }
}
