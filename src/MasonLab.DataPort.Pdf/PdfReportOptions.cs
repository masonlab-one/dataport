using System.Globalization;
using OnePdf.Layout;

namespace MasonLab.DataPort.Pdf;

/// <summary>How <see cref="PdfTableWriter"/> prints a report. Every setting has a default.</summary>
public sealed record PdfReportOptions
{
    /// <summary>The default options.</summary>
    public static PdfReportOptions Default { get; } = new();

    /// <summary>
    /// The most rows a report prints; the rest are left to CSV or Excel, and a note says so. Defaults to 2,000 (about 60
    /// pages, quick enough to render on a request). Null prints every row.
    /// </summary>
    public int? MaxRows { get; init; } = 2_000;

    /// <summary>The culture numbers, amounts and dates print in; null uses the current culture at the time of writing.</summary>
    public CultureInfo? Culture { get; init; }

    /// <summary>The fixed words; defaults to <see cref="PdfReportText.English"/>.</summary>
    public PdfReportText Text { get; init; } = PdfReportText.English;

    /// <summary>The colors of the title, text, rules and fills; defaults to <see cref="PdfReportColors.Default"/>.</summary>
    public PdfReportColors Colors { get; init; } = PdfReportColors.Default;

    /// <summary>
    /// The heading's first line when a write is given no <see cref="PdfReportHeading"/>, such as the app name; null
    /// prints none.
    /// </summary>
    public string? Publisher { get; init; }

    /// <summary>
    /// The clock behind the default note, <c>Generated</c> and the UTC date and time; null prints no note. Defaults to
    /// <see cref="TimeProvider.System"/>.
    /// </summary>
    public TimeProvider? Clock { get; init; } = TimeProvider.System;

    /// <summary>
    /// The fonts to lay out with; null uses a shared registry of the bundled fonts, then the host's fonts for other
    /// scripts (Arabic, Urdu, CJK, emoji). Give your own to share it with other PDFs your app prints.
    /// </summary>
    public TextFontRegistry? Fonts { get; init; }
}
