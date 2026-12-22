namespace MasonLab.DataPort;

/// <summary>Writes an import template in the requested format and names the file for it.</summary>
/// <param name="writers">The template writers, one per format, such as the CSV and Excel ones.</param>
public sealed class TemplateExporter(IEnumerable<ITemplateWriter> writers)
{
    private readonly Dictionary<DataFormat, ITemplateWriter> byFormat = writers.ToDictionary(writer => writer.Format);

    /// <summary>The formats a template may be written in.</summary>
    public IReadOnlyCollection<DataFormat> Formats => byFormat.Keys;

    /// <summary>
    /// <paramref name="template"/> as <paramref name="format"/>, named <paramref name="baseName"/> plus the format's
    /// extension. Throws <see cref="NotSupportedException"/> when no writer for the format was given.
    /// </summary>
    public ExportFile Export(ImportTemplate template, DataFormat format, string baseName)
    {
        ArgumentNullException.ThrowIfNull(template);
        ArgumentException.ThrowIfNullOrWhiteSpace(baseName);
        if (!byFormat.TryGetValue(format, out var writer))
        {
            throw new NotSupportedException($"No template writer for {format} was registered.");
        }

        using var buffer = new MemoryStream();
        writer.Write(template, buffer);
        return new ExportFile(buffer.ToArray(), DataFormats.ContentType(format), baseName + DataFormats.Extension(format));
    }
}
