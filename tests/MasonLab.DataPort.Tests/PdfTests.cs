using System.Globalization;
using MasonLab.DataPort.Pdf;
using Microsoft.Extensions.Time.Testing;
using OnePdf;
using OnePdf.Layout;
using OnePdf.Text;

namespace MasonLab.DataPort.Tests;

public sealed class PdfTests
{
    private static readonly CultureInfo Pakistan = CultureInfo.GetCultureInfo("en-PK");

    private static readonly ExportDocument Orders = new(
        "Orders",
        [new ExportColumn("Customer"), new("Items") { Type = ColumnType.Number, Total = ColumnTotal.Sum }, new("Paid") { Type = ColumnType.Money, Total = ColumnTotal.Sum }, new("Placed") { Type = ColumnType.Date }],
        [["Sara", "2", "1500.5", "2026-12-01"], ["Bilal", "3", "oops", "not a date"]])
    { Currency = "PKR" };

    [Fact]
    public void Prints_the_heading_typed_cells_and_totals_in_the_culture()
    {
        var writer = new PdfTableWriter(new PdfReportOptions { Culture = Pakistan, Publisher = "Acme Traders", Clock = new FakeTimeProvider(new DateTimeOffset(2026, 12, 23, 9, 30, 0, TimeSpan.Zero)) });

        var text = Text(Write(writer, Orders));

        Assert.Contains("Acme Traders", text, StringComparison.Ordinal);
        Assert.Contains("Orders", text, StringComparison.Ordinal);
        Assert.Contains("Generated " + new DateTime(2026, 12, 23).ToString("d", Pakistan), text, StringComparison.Ordinal);
        Assert.Contains("(UTC)", text, StringComparison.Ordinal);
        Assert.Contains("1,500.50 PKR", text, StringComparison.Ordinal);
        Assert.Contains("oops", text, StringComparison.Ordinal);
        Assert.Contains(new DateOnly(2026, 12, 1).ToString("d", Pakistan), text, StringComparison.Ordinal);
        Assert.Contains("not a date", text, StringComparison.Ordinal);
        Assert.Contains("Total", text, StringComparison.Ordinal);
        Assert.Contains("Page 1 of 1", text, StringComparison.Ordinal);
    }

    [Fact]
    public void Prints_in_the_colors_given_and_in_the_defaults_otherwise()
    {
        var colors = PdfReportColors.Default with
        {
            Title = LayoutColor.FromHex("#FF0000"),
            HeaderText = LayoutColor.FromHex("#0000FF"),
            HeaderBackground = LayoutColor.FromHex("#00FF00"),
            StripeBackground = LayoutColor.FromHex("#FFFF00"),
            TotalsBackground = LayoutColor.FromHex("#00FFFF"),
        };

        var custom = Content(Write(new PdfTableWriter(new PdfReportOptions { Colors = colors }), Orders));
        var standard = Content(Write(new PdfTableWriter(), Orders));

        string[] chosen = ["1 0 0 rg", "0 0 1 rg", "0 1 0 rg", "1 1 0 rg", "0 1 1 rg"];
        Assert.All(chosen, color => Assert.Contains(color, custom, StringComparison.Ordinal));
        Assert.All(chosen, color => Assert.DoesNotContain(color, standard, StringComparison.Ordinal));
        Assert.Equal(Text(Write(new PdfTableWriter(new PdfReportOptions { Colors = colors, Clock = null }), Orders)), Text(Write(new PdfTableWriter(new PdfReportOptions { Clock = null }), Orders)));
    }

    [Fact]
    public void A_given_heading_replaces_the_default_one()
    {
        var bytes = new PdfTableWriter(new PdfReportOptions { Publisher = "Default name" })
            .Render(Orders, new PdfReportHeading("Karachi branch", "Generated for the audit"));

        var text = Text(bytes);
        Assert.Contains("Karachi branch", text, StringComparison.Ordinal);
        Assert.Contains("Generated for the audit", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Default name", text, StringComparison.Ordinal);
        using var pdf = PdfDocument.Open(bytes);
        Assert.Equal("Orders", pdf.Info.Title);
        Assert.Equal("Karachi branch", pdf.Info.Author);
    }

    [Fact]
    public void Without_a_clock_or_publisher_prints_only_the_title()
    {
        var text = Text(Write(new PdfTableWriter(new PdfReportOptions { Clock = null }), Orders));

        Assert.DoesNotContain("Generated", text, StringComparison.Ordinal);
        Assert.Contains("Orders", text, StringComparison.Ordinal);
    }

    [Fact]
    public void Caps_the_rows_and_says_so_and_the_header_repeats_on_every_page()
    {
        var rows = Enumerable.Range(1, 150).Select(i => (IReadOnlyList<string?>)[$"Customer {i}", i.ToString(CultureInfo.InvariantCulture)]).ToList();
        var document = new ExportDocument("Big", [new ExportColumn("Customer"), new("Items") { Type = ColumnType.Number, Total = ColumnTotal.Sum }], rows);

        var bytes = Write(new PdfTableWriter(new PdfReportOptions { MaxRows = 120, Culture = CultureInfo.InvariantCulture }), document);

        using var pdf = PdfDocument.Open(bytes);
        var pages = Pages(pdf);
        Assert.True(pages.Count > 1);
        Assert.All(pages, page => Assert.Contains("Customer", page, StringComparison.Ordinal));
        var all = string.Join('\n', pages);
        Assert.Contains("Customer 120", all, StringComparison.Ordinal);
        Assert.DoesNotContain("Customer 121", all, StringComparison.Ordinal);
        Assert.Contains("The first 120 of 150 rows", all, StringComparison.Ordinal);
        Assert.Contains("7,260", all, StringComparison.Ordinal); // 1 + 2 + ... + 120: the totals of the printed rows
        Assert.Contains($"Page {pages.Count} of {pages.Count}", pages[^1], StringComparison.Ordinal);
    }

    [Fact]
    public void A_wide_table_turns_to_landscape()
    {
        var columns = Enumerable.Range(1, 8).Select(i => new ExportColumn($"Column {i}")).ToList();
        var wide = new ExportDocument("Wide", columns, [[.. columns.Select(c => (string?)"x")]]);

        using var portrait = PdfDocument.Open(Write(new PdfTableWriter(), Orders));
        using var landscape = PdfDocument.Open(Write(new PdfTableWriter(), wide));

        Assert.True(portrait.Pages[0].MediaBox.Height > portrait.Pages[0].MediaBox.Width);
        Assert.True(landscape.Pages[0].MediaBox.Width > landscape.Pages[0].MediaBox.Height);
    }

    [Fact]
    public void An_empty_report_says_there_are_no_rows_in_the_given_words()
    {
        var empty = Orders with { Rows = [] };
        var text = Text(Write(new PdfTableWriter(new PdfReportOptions { Text = PdfReportText.English with { NoRows = "Koi row nahin" } }), empty));

        Assert.Contains("Koi row nahin", text, StringComparison.Ordinal);
    }

    [Fact]
    public void The_exporter_names_the_file_and_content_type()
    {
        var file = new TableExporter([new PdfTableWriter()]).Export(Orders, DataFormat.Pdf, "orders");

        Assert.Equal("orders.pdf", file.FileName);
        Assert.Equal("application/pdf", file.ContentType);
        Assert.Equal("%PDF-"u8.ToArray(), file.Content[..5]);
    }

    [Fact]
    public void A_pdf_upload_is_an_unsupported_import()
    {
        var result = new TableImporter([]).Read("%PDF-1.7"u8.ToArray(), "report.pdf");

        Assert.Equal(ImportReadError.UnsupportedFormat, result.Error);
    }

    [Fact]
    public void Writes_to_the_stream_and_leaves_it_open()
    {
        using var stream = new MemoryStream();
        new PdfTableWriter().Write(Orders, stream);

        Assert.True(stream.CanWrite);
        Assert.True(stream.Length > 0);
    }

    private static byte[] Write(PdfTableWriter writer, ExportDocument document)
    {
        using var stream = new MemoryStream();
        writer.Write(document, stream);
        return stream.ToArray();
    }

    private static string Text(byte[] bytes)
    {
        using var pdf = PdfDocument.Open(bytes);
        return string.Join('\n', Pages(pdf));
    }

    private static List<string> Pages(PdfDocument pdf)
    {
        var extractor = PdfTextExtractor.Create(pdf);
        return [.. Enumerable.Range(0, extractor.PageCount).Select(index => extractor.ExtractPage(index).GetText(PdfTextMode.ReadingOrder))];
    }

    // Every page's drawing operators, decoded, such as "1 0 0 rg" for a red fill.
    private static string Content(byte[] bytes)
    {
        using var pdf = PdfDocument.Open(bytes);
        return string.Join('\n', pdf.Pages.SelectMany(page => page.ContentStreams).Select(stream => System.Text.Encoding.Latin1.GetString(stream.GetDecodedBytes().Span)));
    }
}
