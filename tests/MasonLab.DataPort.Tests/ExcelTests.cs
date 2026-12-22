using System.IO.Compression;
using ClosedXML.Excel;
using MasonLab.DataPort.Excel;

namespace MasonLab.DataPort.Tests;

public sealed class ExcelTests
{
    private readonly XlsxTableReader reader = new();

    [Fact]
    public void Exports_typed_cells_totals_and_inert_formula_text()
    {
        var document = new ExportDocument(
            "Orders: 2026/12?",
            [new ExportColumn("Customer"), new("Items") { Type = ColumnType.Number, Total = ColumnTotal.Sum }, new("Paid") { Type = ColumnType.Money, Total = ColumnTotal.Sum }, new("Placed") { Type = ColumnType.Date }, new("Shipped") { Type = ColumnType.Boolean }],
            [["=1+1", "2", "10.50", "2026-12-01", "Yes"], ["Sara", "3", "oops", "not a date", "No"]])
        { Currency = "PKR" };

        using var workbook = Write(document);

        var sheet = workbook.Worksheet(1);
        Assert.Equal("Orders 202612", sheet.Name);
        Assert.False(sheet.Cell("A2").HasFormula);
        Assert.Equal("=1+1", sheet.Cell("A2").GetText());
        Assert.Equal(2d, sheet.Cell("B2").GetDouble());
        Assert.Equal("oops", sheet.Cell("C3").GetText());
        Assert.Equal(new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Unspecified), sheet.Cell("D2").GetDateTime());
        Assert.True(sheet.Cell("E2").GetBoolean());
        Assert.Equal("SUBTOTAL(109,B2:B3)", sheet.Cell("B4").FormulaA1);
        Assert.Equal("Total", sheet.Cell("A4").GetText());
        Assert.Contains("PKR", sheet.Cell("C2").Style.NumberFormat.Format, StringComparison.Ordinal);
        Assert.Equal(1, sheet.SheetView.SplitRow);
    }

    [Fact]
    public void Reads_cells_as_invariant_text_and_formulas_as_their_text()
    {
        var bytes = Workbook(sheet =>
        {
            sheet.Cell("A1").Value = "Name";
            sheet.Cell("B1").Value = "Amount";
            sheet.Cell("C1").Value = "Date";
            sheet.Cell("D1").Value = "Active";
            sheet.Cell("E1").Value = "Total";
            sheet.Cell("A3").Value = "Ali";
            sheet.Cell("B3").Value = 1234.5;
            sheet.Cell("B3").Style.NumberFormat.Format = "#,##0.00 \"PKR\"";
            sheet.Cell("C3").Value = new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Unspecified);
            sheet.Cell("D3").Value = true;
            sheet.Cell("E3").FormulaA1 = "B3*2";
            sheet.Cell("E4").FormulaA1 = "B4*2";
            sheet.Cell("C5").Value = new DateTime(2026, 12, 31, 18, 30, 0, DateTimeKind.Unspecified);
        });

        var result = reader.Read(bytes, ImportLimits.Default);

        Assert.True(result.Succeeded);
        Assert.Equal([3, 5], result.Table.Rows.Select(row => row.Number));
        Assert.Equal(["Ali", "1234.5", "2026-12-31", "true", "=B3*2"], result.Table.Rows[0].Cells);
        Assert.Equal("2026-12-31 18:30:00", result.Table.Rows[1].Cells[2]);
    }

    [Fact]
    public void A_decompression_bomb_is_refused_before_it_is_opened()
    {
        using var buffer = new MemoryStream();
        using (var archive = new ZipArchive(buffer, ZipArchiveMode.Create, leaveOpen: true))
        {
            using var entry = archive.CreateEntry("xl/sharedStrings.xml", CompressionLevel.SmallestSize).Open();
            entry.Write(new byte[4 * 1024 * 1024]);
        }

        Assert.Equal(ImportReadError.ExpandsTooFar, reader.Read(buffer.ToArray(), ImportLimits.Default).Error);
        Assert.Equal(ImportReadError.ExpandsTooFar, reader.Read(buffer.ToArray(), new ImportLimits { MaxExpansionRatio = 100_000, MaxExpandedBytes = 1024 }).Error);
    }

    [Fact]
    public void Broken_and_oversized_files_are_refused()
    {
        Assert.Equal(ImportReadError.Unreadable, reader.Read("Name\nAli\n"u8.ToArray(), ImportLimits.Default).Error);
        Assert.Equal(ImportReadError.TooLarge, reader.Read(new byte[11], new ImportLimits { MaxBytes = 10 }).Error);
        var bytes = Workbook(sheet => sheet.Cell("A1").Value = "Name");
        Assert.Equal(ImportReadError.Empty, reader.Read(bytes, ImportLimits.Default).Error);
    }

    [Fact]
    public void An_export_reads_back()
    {
        var document = new ExportDocument("Users", ["Name", new("Age") { Type = ColumnType.Number }], [["Ali", "30"], ["=cmd", "41"]]);
        var file = new TableExporter([new XlsxTableWriter()]).Export(document, DataFormat.Xlsx, "users");

        var result = new TableImporter([reader]).Read(file.Content, file.FileName);

        Assert.Equal(DataFormats.XlsxContentType, file.ContentType);
        Assert.Equal(["Name", "Age"], result.Table!.Columns);
        Assert.Equal(["=cmd", "41"], result.Table.Rows[1].Cells);
    }

    [Theory]
    [InlineData("Users", "Users")]
    [InlineData("  [Q1]: sales/returns?  ", "Q1 salesreturns")]
    [InlineData("'quoted'", "quoted")]
    [InlineData("***", "Sheet1")]
    [InlineData("A very long title that goes past thirty-one characters", "A very long title that goes pas")]
    public void Titles_become_valid_sheet_names(string title, string expected) => Assert.Equal(expected, SheetNames.From(title));

    private static XLWorkbook Write(ExportDocument document)
    {
        using var buffer = new MemoryStream();
        new XlsxTableWriter().Write(document, buffer);
        return new XLWorkbook(new MemoryStream(buffer.ToArray()));
    }

    internal static byte[] Workbook(Action<IXLWorksheet> fill)
    {
        using var workbook = new XLWorkbook();
        fill(workbook.AddWorksheet("Data"));
        using var buffer = new MemoryStream();
        workbook.SaveAs(buffer);
        return buffer.ToArray();
    }
}
