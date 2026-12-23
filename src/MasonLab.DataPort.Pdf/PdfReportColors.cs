using OnePdf.Layout;

namespace MasonLab.DataPort.Pdf;

/// <summary>
/// The colors a report prints in. Every color has a default; change the ones your brand needs with <c>with</c>, such as
/// <c>PdfReportColors.Default with { Title = LayoutColor.FromHex("#0F766E") }</c>. A null background paints none.
/// </summary>
public sealed record PdfReportColors
{
    /// <summary>The default colors: black text, a blue title, grey rules and no fills.</summary>
    public static PdfReportColors Default { get; } = new();

    /// <summary>The text of the cells, the publisher line and the page numbers. Defaults to black.</summary>
    public LayoutColor Text { get; init; } = LayoutColor.Black;

    /// <summary>The report's title. Defaults to blue, #1976D2.</summary>
    public LayoutColor Title { get; init; } = LayoutColor.FromHex("#1976D2");

    /// <summary>The note under the title and the note that rows were left out. Defaults to grey, #616161.</summary>
    public LayoutColor Note { get; init; } = LayoutColor.FromHex("#616161");

    /// <summary>The line that says the report has no rows. Defaults to grey, #757575.</summary>
    public LayoutColor Muted { get; init; } = LayoutColor.FromHex("#757575");

    /// <summary>The line under the page heading and under the column headers. Defaults to grey, #BDBDBD.</summary>
    public LayoutColor Rule { get; init; } = LayoutColor.FromHex("#BDBDBD");

    /// <summary>The column headers' text; null uses <see cref="Text"/>.</summary>
    public LayoutColor? HeaderText { get; init; }

    /// <summary>The fill behind the column headers; null paints none.</summary>
    public LayoutColor? HeaderBackground { get; init; }

    /// <summary>The line under each row. Defaults to light grey, #EEEEEE; null draws none.</summary>
    public LayoutColor? RowRule { get; init; } = LayoutColor.FromHex("#EEEEEE");

    /// <summary>The fill behind every second row, for striped tables; null paints none.</summary>
    public LayoutColor? StripeBackground { get; init; }

    /// <summary>The totals row's text; null uses <see cref="Text"/>.</summary>
    public LayoutColor? TotalsText { get; init; }

    /// <summary>The fill behind the totals row; null paints none.</summary>
    public LayoutColor? TotalsBackground { get; init; }

    /// <summary>The line above the totals row. Defaults to grey, #757575; null draws none.</summary>
    public LayoutColor? TotalsRule { get; init; } = LayoutColor.FromHex("#757575");
}
