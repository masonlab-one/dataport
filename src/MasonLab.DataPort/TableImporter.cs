namespace MasonLab.DataPort;

/// <summary>Reads an upload with the reader its file name calls for: every import's one entry point.</summary>
/// <param name="readers">The readers, one per format, such as the CSV and Excel ones.</param>
public sealed class TableImporter(IEnumerable<ITableReader> readers)
{
    private readonly Dictionary<DataFormat, ITableReader> byFormat = readers.ToDictionary(reader => reader.Format);

    /// <summary>The formats an upload may be in.</summary>
    public IReadOnlyCollection<DataFormat> Formats => byFormat.Keys;

    /// <summary>
    /// Reads <paramref name="content"/> as the format <paramref name="fileName"/>'s extension names. An unknown
    /// extension, an oversized file or one that cannot be read is a failed result, never an exception.
    /// </summary>
    public ImportReadResult Read(ReadOnlyMemory<byte> content, string fileName, ImportLimits? limits = null)
    {
        ArgumentNullException.ThrowIfNull(fileName);
        limits ??= ImportLimits.Default;
        if (DataFormats.FromFileName(fileName) is not { } format || !byFormat.TryGetValue(format, out var reader))
        {
            return ImportReadResult.Failed(ImportReadError.UnsupportedFormat);
        }

        return content.Length > limits.MaxBytes ? ImportReadResult.Failed(ImportReadError.TooLarge) : reader.Read(content, limits);
    }

    /// <summary>
    /// Reads an upload stream, copying at most <see cref="ImportLimits.MaxBytes"/> of it, so a large upload is refused
    /// without being held in memory.
    /// </summary>
    public async Task<ImportReadResult> ReadAsync(Stream content, string fileName, ImportLimits? limits = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(fileName);
        limits ??= ImportLimits.Default;
        if (DataFormats.FromFileName(fileName) is not { } format || !byFormat.ContainsKey(format))
        {
            return ImportReadResult.Failed(ImportReadError.UnsupportedFormat);
        }

        using var buffer = new MemoryStream();
        var chunk = new byte[81_920];
        int read;
        while ((read = await content.ReadAsync(chunk, cancellationToken).ConfigureAwait(false)) > 0)
        {
            if (buffer.Length + read > limits.MaxBytes)
            {
                return ImportReadResult.Failed(ImportReadError.TooLarge);
            }

            await buffer.WriteAsync(chunk.AsMemory(0, read), cancellationToken).ConfigureAwait(false);
        }

        return Read(buffer.GetBuffer().AsMemory(0, (int)buffer.Length), fileName, limits);
    }
}
