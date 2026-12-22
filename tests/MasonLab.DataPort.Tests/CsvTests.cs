using System.Text;
using MasonLab.DataPort.Csv;

namespace MasonLab.DataPort.Tests;

public sealed class CsvTests
{
    private readonly CsvTableReader reader = new();

    [Fact]
    public void Reads_with_a_detected_separator_and_the_file_s_own_line_numbers()
    {
        var result = Read("\uFEFFName;Email\n\nAli;ali@example.com\n\"Sara; Khan\";\"multi\nline\"\n;\n");

        Assert.True(result.Succeeded);
        Assert.Equal(["Name", "Email"], result.Table.Columns);
        Assert.Equal([3, 4], result.Table.Rows.Select(row => row.Number));
        Assert.Equal(["Sara; Khan", "multi\nline"], result.Table.Rows[1].Cells);
    }

    [Fact]
    public void Formulas_stay_text()
    {
        var result = Read("Name\n=HYPERLINK(\"http://example.com\")\n");

        Assert.Equal("=HYPERLINK(\"http://example.com\")", result.Table!.Rows[0].Cells[0]);
    }

    [Fact]
    public void Empty_files_and_files_past_the_limits_are_refused()
    {
        Assert.Equal(ImportReadError.Empty, Read("").Error);
        Assert.Equal(ImportReadError.Empty, Read("Name\n\n\n").Error);
        Assert.Equal(ImportReadError.TooManyRows, Read("Name\na\nb\nc\n", new ImportLimits { MaxRows = 2 }).Error);
        Assert.Equal(ImportReadError.TooLarge, Read("Name\na\n", new ImportLimits { MaxBytes = 4 }).Error);
    }

    [Fact]
    public void Exports_start_with_a_bom_and_escape_formulas_but_not_negative_numbers()
    {
        var document = new ExportDocument("Users", ["Name", "=Header", "Balance"], [["=SUM(A1:A9)", "@cmd", "-12.50"], ["Ali, Khan", null, "+5"]]);
        using var buffer = new MemoryStream();

        new CsvTableWriter().Write(document, buffer);

        var bytes = buffer.ToArray();
        Assert.Equal([0xEF, 0xBB, 0xBF], bytes[..3]);
        var lines = Encoding.UTF8.GetString(bytes[3..]).Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(["Name,\"'=Header\",Balance", "\"'=SUM(A1:A9)\",\"'@cmd\",-12.50", "\"Ali, Khan\",,+5"], lines);
    }

    [Fact]
    public void The_template_holds_the_header_and_example_without_computed_columns()
    {
        var template = new ImportTemplate("Orders", [new("Item") { Example = "Pen" }, new("Quantity") { Example = "2" }, new("Total") { Formula = "={Quantity}*2" }]);
        using var buffer = new MemoryStream();

        new CsvTemplateWriter().Write(template, buffer);

        var text = Encoding.UTF8.GetString(buffer.ToArray()).TrimStart('\uFEFF');
        Assert.Equal(["Item,Quantity", "Pen,2"], text.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries));
    }

    [Fact]
    public void A_written_export_reads_back()
    {
        var document = new ExportDocument("Users", ["Name", "City"], [["Ali", "Karachi"], ["Sara", "Lahore, Punjab"]]);
        var file = new TableExporter([new CsvTableWriter()]).Export(document, DataFormat.Csv, "users");

        var result = new TableImporter([reader]).Read(file.Content, file.FileName);

        Assert.Equal(["Name", "City"], result.Table!.Columns);
        Assert.Equal(["Sara", "Lahore, Punjab"], result.Table.Rows[1].Cells);
    }

    private ImportReadResult Read(string text, ImportLimits? limits = null) =>
        reader.Read(Encoding.UTF8.GetBytes(text), limits ?? ImportLimits.Default);
}
