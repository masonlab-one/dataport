using OnePdf.Layout;

namespace MasonLab.DataPort.Pdf;

/// <summary>
/// A tabular A4 report; wide reports turn to landscape. Every value arrives formatted, so the layout owns no culture.
/// </summary>
internal sealed class PdfReportLayout(PdfReportModel report, PdfReportColors colors)
{
    // Above these the columns no longer fit a portrait page at a readable size.
    private const int PortraitColumns = 6;
    private const int PortraitCharacters = 100;
    private const int MinimumWeight = 4;
    private const int MaximumWeight = 40;
    private const int WeightSampleRows = 200;
    private const int SemiBold = 600;

    /// <summary>Whether the columns need a landscape page: many of them, or more text across than a portrait line holds.</summary>
    public bool Landscape => report.Columns.Count > PortraitColumns || Weights().Sum() > PortraitCharacters;

    /// <summary>The report laid out on A4 pages.</summary>
    public LayoutDocument Compose() => LayoutDocument.Compose(document =>
    {
        document.Title(report.Title);
        if (report.Heading.Publisher is { } publisher)
        {
            document.Author(publisher);
        }

        document.Page(page =>
        {
            page.Size(PageSize.A4);
            if (Landscape)
            {
                page.Landscape();
            }

            page.Margin(30);
            page.DefaultTextStyle(text => text.FontSize(9).FontColor(colors.Text));
            page.Header().Content(Header);
            page.Content().PaddingTop(10).PaddingBottom(10).Content(Content);
            // Shaped once the page count is known, so the line has no room reserved for longer numbers.
            page.Footer().AlignCenter().PageNumberText(report.Text.PageNumber);
        });
    });

    // Synthetic bold stands in for a script whose host font has no bold face.
    private static void Strong(TextDescriptor text) => text.Weight(SemiBold).SyntheticBold(true);

    private static void Cell(TableCellSlot cell, PdfReportModel.Column column, string value, CellStyle style)
    {
        var (top, bottom, color, strong) = style;
        if (top is { } above)
        {
            cell.CellBorderTop(1, above);
        }

        if (bottom is { } below)
        {
            cell.CellBorderBottom(1, below);
        }

        cell.CellPadding(strong ? 4 : 3, 3, strong ? 4 : 3, 3);
        var text = cell.Text(value);
        if (strong)
        {
            Strong(text);
        }

        if (color is { } ink)
        {
            text.FontColor(ink);
        }

        if (column.AlignRight)
        {
            text.AlignRight();
        }
    }

    // Each column's share of the width: its longest header or sampled cell, kept between a narrow and a wide bound.
    private List<int> Weights() =>
        [.. report.Columns.Select((column, index) => Math.Clamp(
            report.Rows.Take(WeightSampleRows)
                .Select(row => index < row.Count ? row[index].Length : 0)
                .Append(column.Header.Length)
                .Max(),
            MinimumWeight,
            MaximumWeight))];

    private void Header(Slot slot) =>
        slot.PaddingBottom(8).BorderBottom(1, colors.Rule).PaddingBottom(4).Column(column =>
        {
            if (report.Heading.Publisher is { } publisher)
            {
                Strong(column.Item().Text(publisher).FontSize(11));
            }

            Strong(column.Item().Text(report.Title).FontSize(16).FontColor(colors.Title));
            if (report.Heading.Note is { } note)
            {
                column.Item().PaddingTop(2).Text(note).FontColor(colors.Note);
            }
        });

    private void Content(Slot slot)
    {
        if (report.Columns.Count == 0 || report.Rows.Count == 0)
        {
            slot.Text(report.Text.NoRows).FontColor(colors.Muted);
            return;
        }

        var weights = Weights();
        slot.Column(column =>
        {
            column.Item().Table(table => Table(table, weights));
            if (report.TruncationNote is { } note)
            {
                column.Item().PaddingTop(6).Text(note).Italic().FontColor(colors.Note);
            }
        });
    }

    private void Table(TableDescriptor table, List<int> weights)
    {
        table.Columns(columns =>
        {
            foreach (var weight in weights)
            {
                columns.Relative(weight);
            }
        });
        if (colors.StripeBackground is { } stripe)
        {
            table.RowBackground(index => index % 2 == 1 ? stripe : null);
        }

        // A header row repeats at the top of every page the table runs onto.
        var headerStyle = new CellStyle(null, colors.Rule, colors.HeaderText, Bold: true);
        var rowStyle = new CellStyle(null, colors.RowRule, null, Bold: false);
        var totalsStyle = new CellStyle(colors.TotalsRule, null, colors.TotalsText, Bold: true);
        table.HeaderRow(header =>
        {
            if (colors.HeaderBackground is { } fill)
            {
                header.Background(fill);
            }

            foreach (var column in report.Columns)
            {
                Cell(header.Cell(), column, column.Header, headerStyle);
            }
        });
        foreach (var row in report.Rows)
        {
            table.Row(cells =>
            {
                for (var index = 0; index < report.Columns.Count; index++)
                {
                    Cell(cells.Cell(), report.Columns[index], index < row.Count ? row[index] : string.Empty, rowStyle);
                }
            });
        }

        if (report.Totals is { } totals)
        {
            table.Row(cells =>
            {
                if (colors.TotalsBackground is { } fill)
                {
                    cells.Background(fill);
                }

                for (var index = 0; index < report.Columns.Count; index++)
                {
                    Cell(cells.Cell(), report.Columns[index], index < totals.Count ? totals[index] : string.Empty, totalsStyle);
                }
            });
        }
    }

    /// <summary>The lines above and below a cell, its text color (null keeps the page's) and whether it is bold.</summary>
    private readonly record struct CellStyle(LayoutColor? Top, LayoutColor? Bottom, LayoutColor? Color, bool Bold);
}
