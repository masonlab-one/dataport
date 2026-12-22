namespace MasonLab.DataPort;

/// <summary>Writes an export in the requested format and names the file for it: every export's one writer.</summary>
/// <param name="writers">The writers, one per format, such as the CSV and Excel ones.</param>
public sealed class TableExporter(IEnumerable<ITableWriter> writers)
{
    private readonly Dictionary<DataFormat, ITableWriter> byFormat = writers.ToDictionary(writer => writer.Format);

    /// <summary>The formats an export may be written in.</summary>
    public IReadOnlyCollection<DataFormat> Formats => byFormat.Keys;

    /// <summary>
    /// <paramref name="document"/> as <paramref name="format"/>, named <paramref name="baseName"/> plus the format's
    /// extension. Throws <see cref="NotSupportedException"/> when no writer for the format was given.
    /// </summary>
    public ExportFile Export(ExportDocument document, DataFormat format, string baseName)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentException.ThrowIfNullOrWhiteSpace(baseName);
        if (!byFormat.TryGetValue(format, out var writer))
        {
            throw new NotSupportedException($"No writer for {format} was registered.");
        }

        using var buffer = new MemoryStream();
        writer.Write(document, buffer);
        return new ExportFile(buffer.ToArray(), DataFormats.ContentType(format), baseName + DataFormats.Extension(format));
    }
}
