using System.Globalization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace MasonLab.DataPort.Pdf;

/// <summary>
/// Prints an <see cref="ExportDocument"/> as a tabular A4 report: a heading, the title, a table whose header row repeats
/// on every page, a totals row and page numbers. Wide tables turn to landscape. Cells print in the culture by their
/// column type, so the same document gives the same figures as the Excel export. Thread-safe; keep one instance.
/// </summary>
public sealed partial class PdfTableWriter : ITableWriter
{
    private readonly PdfReportOptions options;
    private readonly ILogger logger;

    /// <summary>A writer with the given options, or the defaults.</summary>
    /// <param name="options">How reports print; null uses <see cref="PdfReportOptions.Default"/>.</param>
    /// <param name="logger">Gets one warning per report that printed with layout notes, such as a missing glyph.</param>
    public PdfTableWriter(PdfReportOptions? options = null, ILogger<PdfTableWriter>? logger = null)
    {
        this.options = options ?? PdfReportOptions.Default;
        this.logger = (ILogger?)logger ?? NullLogger.Instance;
    }

    /// <inheritdoc />
    public DataFormat Format => DataFormat.Pdf;

    /// <summary>
    /// Writes <paramref name="document"/> with the default heading: <see cref="PdfReportOptions.Publisher"/>, and
    /// <c>Generated</c> with the UTC date and time from <see cref="PdfReportOptions.Clock"/>.
    /// </summary>
    /// <param name="document">The table.</param>
    /// <param name="destination">Where the PDF goes; it stays open.</param>
    public void Write(ExportDocument document, Stream destination) => Write(document, DefaultHeading(), destination);

    /// <summary>Writes <paramref name="document"/> under <paramref name="heading"/>, such as one naming the reader's organization.</summary>
    /// <param name="document">The table.</param>
    /// <param name="heading">The lines above and below the title.</param>
    /// <param name="destination">Where the PDF goes; it stays open.</param>
    public void Write(ExportDocument document, PdfReportHeading heading, Stream destination)
    {
        ArgumentNullException.ThrowIfNull(destination);
        var bytes = Render(document, heading);
        destination.Write(bytes);
    }

    /// <summary>The PDF of <paramref name="document"/> under <paramref name="heading"/>, as bytes.</summary>
    /// <param name="document">The table.</param>
    /// <param name="heading">The lines above and below the title.</param>
    /// <returns>The PDF.</returns>
    public byte[] Render(ExportDocument document, PdfReportHeading heading)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(heading);
        var layout = new PdfReportLayout(PdfReportComposer.Compose(document, heading, options), options.Colors).Compose();
        layout.Options.Fonts = options.Fonts ?? PdfReportFonts.Registry;
        var bytes = layout.ToBytes();
        // The PDF still prints; a missing glyph or squeezed number is worth one line so an operator can add a font.
        if (layout.Diagnostics.Count > 0)
        {
            LogLayoutNotes(logger, document.Title, layout.Diagnostics.Count, layout.Diagnostics[0].Message);
        }

        return bytes;
    }

    private PdfReportHeading DefaultHeading()
    {
        if (options.Clock is not { } clock)
        {
            return new PdfReportHeading(options.Publisher, null);
        }

        var culture = options.Culture ?? CultureInfo.CurrentCulture;
        var now = clock.GetUtcNow().UtcDateTime;
        var generated = $"{now.ToString("d", culture)} {now.ToString("t", culture)} (UTC)";
        return new PdfReportHeading(options.Publisher, string.Format(culture, options.Text.Generated, generated));
    }

    [LoggerMessage(EventId = 1, Level = LogLevel.Warning, Message = "The {Title} PDF printed with {Count} layout note(s); the first: {First}")]
    private static partial void LogLayoutNotes(ILogger logger, string title, int count, string first);
}
