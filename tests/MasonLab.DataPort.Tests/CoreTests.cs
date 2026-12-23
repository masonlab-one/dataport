namespace MasonLab.DataPort.Tests;

public sealed class CoreTests
{
    [Theory]
    [InlineData("users.csv", DataFormat.Csv)]
    [InlineData("Users.XLSX", DataFormat.Xlsx)]
    [InlineData("archive.tar.csv", DataFormat.Csv)]
    [InlineData("report.Pdf", DataFormat.Pdf)]
    public void A_file_name_names_its_format(string fileName, DataFormat expected) =>
        Assert.Equal(expected, DataFormats.FromFileName(fileName));

    [Theory]
    [InlineData("users.xls")]
    [InlineData("users")]
    [InlineData("users.csv.exe")]
    public void Other_extensions_name_no_format(string fileName) => Assert.Null(DataFormats.FromFileName(fileName));

    [Theory]
    [InlineData("=1+1", true)]
    [InlineData("=HYPERLINK(\"http://x\")", true)]
    [InlineData("@SUM(A1)", true)]
    [InlineData("+92 300 1234567", true)]
    [InlineData("-A1", true)]
    [InlineData("\tcmd", true)]
    [InlineData("-12.5", false)]
    [InlineData("+7", false)]
    [InlineData("-", true)]
    [InlineData("hello", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void Formula_like_text_is_spotted_but_signed_numbers_are_not(string? text, bool expected) =>
        Assert.Equal(expected, FormulaGuard.IsFormulaLike(text));

    [Theory]
    [InlineData("1,234.50", ColumnType.Number, true)]
    [InlineData("12,5", ColumnType.Money, true)]
    [InlineData("abc", ColumnType.Number, false)]
    [InlineData("2026-12-31", ColumnType.Date, true)]
    [InlineData("31/12/2026", ColumnType.Date, false)]
    [InlineData("2026-12-31 18:30:00", ColumnType.DateTime, true)]
    [InlineData("2026-12-31T18:30:00Z", ColumnType.DateTime, true)]
    [InlineData("2026-12-31 18:30", ColumnType.DateTime, true)]
    [InlineData("YES", ColumnType.Boolean, true)]
    [InlineData("0", ColumnType.Boolean, true)]
    [InlineData("maybe", ColumnType.Boolean, false)]
    [InlineData("anything", ColumnType.Text, true)]
    public void Cells_fit_their_type(string text, ColumnType type, bool expected) =>
        Assert.Equal(expected, CellParser.Fits(text, type));

    [Fact]
    public void Totals_apply_to_numbers_and_amounts_only()
    {
        var document = new ExportDocument(
            "Orders",
            [new ExportColumn("Customer") { Total = ColumnTotal.Sum }, new("Items") { Type = ColumnType.Number, Total = ColumnTotal.Sum }, new("Paid") { Type = ColumnType.Money, Total = ColumnTotal.Average }, new("Note") { Total = ColumnTotal.Count }],
            [["A", "2", "10.50", "x"], ["B", "3", "not a number", null], ["C", "", "20.50", ""]]);

        Assert.Equal(ColumnTotal.None, document.TotalOf(0));
        Assert.Equal(5m, document.TotalValue(1));
        Assert.Equal(15.5m, document.TotalValue(2));
        Assert.Equal(1m, document.TotalValue(3));
        Assert.Equal(0, document.TotalsLabelColumn());
        Assert.True(document.HasTotals);
    }

    [Fact]
    public void A_document_without_totals_has_none() =>
        Assert.False(new ExportDocument("Plain", ["A", "B"], [["1", "2"]]).HasTotals);

    [Fact]
    public void Rows_make_a_table_with_the_first_as_header()
    {
        var result = ImportReadResult.FromRows([Row(1, "Name"), Row(3, "Ali"), Row(4, "Sara")], maxRows: 2);

        Assert.True(result.Succeeded);
        Assert.Equal(["Name"], result.Table.Columns);
        Assert.Equal([3, 4], result.Table.Rows.Select(row => row.Number));
    }

    [Fact]
    public void A_header_alone_is_empty_and_rows_past_the_limit_are_refused()
    {
        Assert.Equal(ImportReadError.Empty, ImportReadResult.FromRows([], 10).Error);
        Assert.Equal(ImportReadError.Empty, ImportReadResult.FromRows([Row(1, "Name")], 10).Error);
        Assert.Equal(ImportReadError.TooManyRows, ImportReadResult.FromRows([Row(1, "Name"), Row(2, "a"), Row(3, "b"), Row(4, "c")], 2).Error);
    }

    [Fact]
    public void A_table_finds_columns_in_any_case_and_spacing()
    {
        var table = new ImportTable([" Email ", "Name"], [Row(2, "a@example.com", "Ali")]);

        Assert.Equal(0, table.IndexOf("email"));
        Assert.Equal(-1, table.IndexOf("Phone"));
        Assert.Equal("Ali", table.Cell(table.Rows[0], "NAME"));
        Assert.Equal(string.Empty, table.Cell(table.Rows[0], "Phone"));
    }

    [Fact]
    public async Task The_importer_refuses_unknown_formats_and_oversized_uploads()
    {
        var importer = new TableImporter([new FakeReader()]);
        var limits = new ImportLimits { MaxBytes = 10 };

        Assert.Equal(ImportReadError.UnsupportedFormat, importer.Read(new byte[1], "users.xlsx").Error);
        Assert.Equal(ImportReadError.TooLarge, importer.Read(new byte[11], "users.csv", limits).Error);
        Assert.True(importer.Read(new byte[10], "users.csv", limits).Succeeded);
        Assert.Equal(ImportReadError.TooLarge, (await importer.ReadAsync(new MemoryStream(new byte[11]), "users.csv", limits, TestContext.Current.CancellationToken)).Error);
        Assert.True((await importer.ReadAsync(new MemoryStream(new byte[10]), "users.csv", limits, TestContext.Current.CancellationToken)).Succeeded);
    }

    [Fact]
    public void The_exporter_names_the_file_for_its_format()
    {
        var exporter = new TableExporter([new FakeWriter()]);

        var file = exporter.Export(new ExportDocument("T", ["A"], []), DataFormat.Csv, "users-2026-12-22");

        Assert.Equal("users-2026-12-22.csv", file.FileName);
        Assert.Equal("text/csv", file.ContentType);
        Assert.Equal([1, 2, 3], file.Content);
        Assert.Throws<NotSupportedException>(() => exporter.Export(new ExportDocument("T", ["A"], []), DataFormat.Xlsx, "users"));
    }

    private static ImportRow Row(int number, params string[] cells) => new(number, cells);

    private sealed class FakeReader : ITableReader
    {
        public DataFormat Format => DataFormat.Csv;

        public ImportReadResult Read(ReadOnlyMemory<byte> content, ImportLimits limits) =>
            ImportReadResult.Of(new ImportTable(["A"], [new ImportRow(2, ["x"])]));
    }

    private sealed class FakeWriter : ITableWriter
    {
        public DataFormat Format => DataFormat.Csv;

        public void Write(ExportDocument document, Stream destination) => destination.Write([1, 2, 3]);
    }
}
