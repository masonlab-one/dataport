namespace MasonLab.DataPort;

/// <summary>A file's header and its non-blank data rows.</summary>
/// <param name="Columns">The header cells, in file order.</param>
/// <param name="Rows">The data rows, in file order.</param>
public sealed record ImportTable(IReadOnlyList<string> Columns, IReadOnlyList<ImportRow> Rows)
{
    /// <summary>The position of the column named <paramref name="name"/>, matched in any case and without surrounding spaces; -1 when absent.</summary>
    public int IndexOf(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        for (var index = 0; index < Columns.Count; index++)
        {
            if (string.Equals(Columns[index].Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return index;
            }
        }

        return -1;
    }

    /// <summary>The trimmed cell of <paramref name="row"/> in the column named <paramref name="column"/>; empty when the column is absent.</summary>
    public string Cell(ImportRow row, string column)
    {
        ArgumentNullException.ThrowIfNull(row);
        return row.Cell(IndexOf(column));
    }
}
