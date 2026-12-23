namespace MasonLab.DataPort.Pdf;

/// <summary>The fixed words a report prints, in English by default; give translated ones for another language.</summary>
public sealed record PdfReportText
{
    /// <summary>The English words.</summary>
    public static PdfReportText English { get; } = new();

    /// <summary>The footer of every page; <c>{page}</c> and <c>{total}</c> become the numbers.</summary>
    public string PageNumber { get; init; } = "Page {page} of {total}";

    /// <summary>Printed in place of the table when the report has no rows.</summary>
    public string NoRows { get; init; } = "No rows match this report.";

    /// <summary>
    /// Printed under a capped table, a composite format: <c>{0}</c> is the rows printed, <c>{1}</c> the rows exported.
    /// </summary>
    public string Truncated { get; init; } = "The first {0:N0} of {1:N0} rows, and their totals. Export CSV or Excel for all of them.";

    /// <summary>The default note under the title, a composite format: <c>{0}</c> is the date and time generated.</summary>
    public string Generated { get; init; } = "Generated {0}";
}
