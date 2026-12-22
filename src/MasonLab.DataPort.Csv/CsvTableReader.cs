using CsvHelper;

namespace MasonLab.DataPort.Csv;

/// <summary>
/// Reads a CSV upload: the first line is the header, the separator (comma, semicolon, tab or pipe) is detected, blank
/// lines are skipped but keep their numbers, and every cell is text. A leading UTF-8 BOM is ignored.
/// </summary>
public sealed class CsvTableReader : ITableReader
{
    // One record may not grow past this, so a file of one unterminated quote is refused rather than buffered whole.
    private const int MaxRecordBytes = 1024 * 1024;

    private static readonly CsvReaderOptions Options = CsvReaderOptions.Default with
    {
        HasHeader = false,
        SkipEmptyLines = false,
        MaxRecordSize = MaxRecordBytes,
    };

    /// <inheritdoc />
    public DataFormat Format => DataFormat.Csv;

    /// <inheritdoc />
    public ImportReadResult Read(ReadOnlyMemory<byte> content, ImportLimits limits)
    {
        ArgumentNullException.ThrowIfNull(limits);
        if (content.Length > limits.MaxBytes)
        {
            return ImportReadResult.Failed(ImportReadError.TooLarge);
        }

        try
        {
            return ImportReadResult.FromRows(Rows(content), limits.MaxRows);
        }
        catch (Exception exception) when (exception is CsvFormatException or InvalidDataException or FormatException or ArgumentException)
        {
            return ImportReadResult.Failed(ImportReadError.Unreadable);
        }
    }

    private static IEnumerable<ImportRow> Rows(ReadOnlyMemory<byte> content)
    {
        using var reader = CsvReader.Create(content, Options);
        while (reader.Read())
        {
            var cells = new List<string>(reader.FieldCount);
            for (var field = 0; field < reader.FieldCount; field++)
            {
                cells.Add(reader.GetString(field));
            }

            if (cells.Exists(cell => !string.IsNullOrWhiteSpace(cell)))
            {
                yield return new ImportRow(checked((int)reader.RowNumber), cells);
            }
        }
    }
}
