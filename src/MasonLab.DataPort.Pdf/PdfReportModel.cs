namespace MasonLab.DataPort.Pdf;

/// <summary>A report with every cell already formatted for its reader, so the layout owns no culture.</summary>
internal sealed record PdfReportModel(
    string Title,
    PdfReportHeading Heading,
    IReadOnlyList<PdfReportModel.Column> Columns,
    IReadOnlyList<IReadOnlyList<string>> Rows,
    IReadOnlyList<string>? Totals,
    string? TruncationNote,
    PdfReportText Text)
{
    /// <summary>A column's header, and whether its cells are figures that align right.</summary>
    public sealed record Column(string Header, bool AlignRight);
}
