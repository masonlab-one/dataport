namespace MasonLab.DataPort;

/// <summary>Reads an uploaded file of one format into an <see cref="ImportTable"/>.</summary>
public interface ITableReader
{
    /// <summary>The format this reader reads.</summary>
    DataFormat Format { get; }

    /// <summary>
    /// Reads <paramref name="content"/>: its first row is the header, every cell is text, and blank rows are skipped.
    /// A file that cannot be read, holds no data rows or breaks <paramref name="limits"/> is a failed result, never an
    /// exception.
    /// </summary>
    ImportReadResult Read(ReadOnlyMemory<byte> content, ImportLimits limits);
}
