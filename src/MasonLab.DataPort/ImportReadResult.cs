using System.Diagnostics.CodeAnalysis;

namespace MasonLab.DataPort;

/// <summary>The table a file holds, or why it could not be read.</summary>
public sealed record ImportReadResult
{
    private ImportReadResult(ImportTable? table, ImportReadError? error)
    {
        Table = table;
        Error = error;
    }

    /// <summary>The table read; null when the read failed.</summary>
    public ImportTable? Table { get; }

    /// <summary>Why the read failed; null when it succeeded.</summary>
    public ImportReadError? Error { get; }

    /// <summary>Whether the file was read.</summary>
    [MemberNotNullWhen(true, nameof(Table))]
    [MemberNotNullWhen(false, nameof(Error))]
    public bool Succeeded => Table is not null;

    /// <summary>A successful read of <paramref name="table"/>.</summary>
    public static ImportReadResult Of(ImportTable table)
    {
        ArgumentNullException.ThrowIfNull(table);
        return new(table, null);
    }

    /// <summary>A failed read.</summary>
    public static ImportReadResult Failed(ImportReadError error) => new(null, error);

    /// <summary>
    /// The table a reader's non-blank rows make: the first row is the header, the rest are data. No rows, or a header
    /// alone, is <see cref="ImportReadError.Empty"/>; more than <paramref name="maxRows"/> data rows is
    /// <see cref="ImportReadError.TooManyRows"/>, found without reading past the limit.
    /// </summary>
    public static ImportReadResult FromRows(IEnumerable<ImportRow> rows, int maxRows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        using var records = rows.GetEnumerator();
        if (!records.MoveNext())
        {
            return Failed(ImportReadError.Empty);
        }

        var header = records.Current.Cells;
        List<ImportRow> data = [];
        while (records.MoveNext())
        {
            if (data.Count == maxRows)
            {
                return Failed(ImportReadError.TooManyRows);
            }

            data.Add(records.Current);
        }

        return data.Count == 0 ? Failed(ImportReadError.Empty) : Of(new ImportTable(header, data));
    }
}
