using ClosedXML.Excel;
using MasonLab.DataPort.Excel;
using MasonLab.DataPort.Excel.Templates;

namespace MasonLab.DataPort.Tests;

public sealed class TemplateTests
{
    private static readonly IReadOnlyList<string> Cities = [.. Enumerable.Range(1, 60).Select(number => $"City number {number}")];

    private static readonly ImportTemplate Orders = new(
        "Orders",
        [
            new ImportColumn("Code") { Required = true, Example = "00123", Note = "Keep leading zeros." },
            new ImportColumn("Status") { Choices = ["Open", "Closed"], Example = "Open" },
            new ImportColumn("Quantity") { Type = ColumnType.Number, Required = true, Example = "2" },
            new ImportColumn("Unit price") { Type = ColumnType.Money, Example = "150.50" },
            new ImportColumn("Total") { Type = ColumnType.Money, Formula = "={Quantity}*{unit price}" },
            new ImportColumn("Ordered") { Type = ColumnType.Date, Example = "2026-12-31" },
            new ImportColumn("Gift") { Type = ColumnType.Boolean },
            new ImportColumn("City") { Choices = Cities },
        ])
    {
        PreparedRows = 50,
        Instructions = "One row per order.",
    };

    [Fact]
    public void The_data_sheet_has_notes_dropdowns_checks_and_formulas()
    {
        using var workbook = Write(Orders);

        var sheet = workbook.Worksheet(1);
        Assert.Equal("Orders", sheet.Name);
        Assert.Equal(["Code", "Status", "Quantity", "Unit price", "Total", "Ordered", "Gift", "City"], Enumerable.Range(1, 8).Select(column => sheet.Cell(1, column).GetText()));
        Assert.Equal("Required. Keep leading zeros.", sheet.Cell("A1").GetComment().Text);
        Assert.Equal("Calculated for you; not imported.", sheet.Cell("E1").GetComment().Text);
        Assert.Equal("@", sheet.Cell("A30").Style.NumberFormat.Format);
        Assert.Equal("00123", sheet.Cell("A2").GetText());
        Assert.Equal(2d, sheet.Cell("C2").GetDouble());
        Assert.Equal("IF(COUNTA(C2,D2)=0,\"\",C2*D2)", sheet.Cell("E2").FormulaA1);
        Assert.Equal("IF(COUNTA(C51,D51)=0,\"\",C51*D51)", sheet.Cell("E51").FormulaA1);
        Assert.False(sheet.Cell("E52").HasFormula);

        var status = sheet.Cell("B10").GetDataValidation();
        Assert.Equal(XLAllowedValues.List, status.AllowedValues);
        Assert.Equal("\"Open,Closed\"", status.Value);
        Assert.Equal("\"Yes,No\"", sheet.Cell("G10").GetDataValidation().Value);
        Assert.Equal(XLAllowedValues.Decimal, sheet.Cell("C10").GetDataValidation().AllowedValues);
        Assert.Equal(XLAllowedValues.Date, sheet.Cell("F10").GetDataValidation().AllowedValues);
        Assert.Contains("Lists", sheet.Cell("H10").GetDataValidation().Value, StringComparison.Ordinal);
        Assert.Equal(XLWorksheetVisibility.Hidden, workbook.Worksheet("Lists").Visibility);
        Assert.Equal("City number 60", workbook.Worksheet("Lists").Cell("A60").GetText());
    }

    [Fact]
    public void The_instructions_sheet_lists_every_column()
    {
        using var workbook = Write(Orders);

        var guide = workbook.Worksheet("Instructions");
        Assert.Equal("One row per order.", guide.Cell("A1").GetText());
        Assert.Equal("Column", guide.Cell("A3").GetText());
        Assert.Equal(["Code", "Yes", "Text", "", "Keep leading zeros.", "00123"], Enumerable.Range(1, 6).Select(column => guide.Cell(4, column).GetText()));
        Assert.Equal(["Total", "Calculated", "Amount"], Enumerable.Range(1, 3).Select(column => guide.Cell(8, column).GetText()));
        Assert.Equal("Open, Closed", guide.Cell(5, 4).GetText());
    }

    [Fact]
    public void A_template_reads_back_as_its_example_row_and_rows_of_formulas_are_blank()
    {
        var reader = new XlsxTableReader();

        var withExample = reader.Read(Bytes(Orders), ImportLimits.Default);
        var withoutExample = reader.Read(Bytes(Orders with { IncludeExample = false }), ImportLimits.Default);

        Assert.Equal([2], withExample.Table!.Rows.Select(row => row.Number));
        Assert.Equal(["00123", "Open", "2", "150.5", "=IF(COUNTA(C2,D2)=0,\"\",C2*D2)", "2026-12-31", "", ""], withExample.Table.Rows[0].Cells);
        Assert.True(ImportCheck.Run(withExample.Table, Orders.Columns).Passed);
        Assert.Equal(ImportReadError.Empty, withoutExample.Error);
    }

    [Fact]
    public void A_filled_template_passes_the_check()
    {
        using var workbook = new XLWorkbook(new MemoryStream(Bytes(Orders with { IncludeExample = false })));
        var sheet = workbook.Worksheet(1);
        sheet.Cell("A2").Value = "00042";
        sheet.Cell("C2").Value = 3;
        sheet.Cell("G2").Value = "Yes";
        sheet.Cell("H2").Value = "City number 7";
        sheet.Cell("A4").Value = "00043";
        sheet.Cell("B4").Value = "Pending";
        using var filled = new MemoryStream();
        workbook.SaveAs(filled);

        var table = new XlsxTableReader().Read(filled.ToArray(), ImportLimits.Default).Table!;
        var result = ImportCheck.Run(table, Orders.Columns);

        Assert.Equal([2], result.ValidRows.Select(row => row.Number));
        Assert.Equal(["NotAChoice", "Required"], result.Errors.Select(error => error.Code));
        Assert.Equal("00042", table.Cell(result.ValidRows[0], "Code"));
    }

    [Fact]
    public void A_formula_naming_an_unknown_column_is_a_setup_mistake()
    {
        var template = new ImportTemplate("T", [new ImportColumn("A"), new ImportColumn("B") { Formula = "={Missing}+1" }]);

        var error = Assert.Throws<ArgumentException>(() => Bytes(template));
        Assert.Contains("'Missing'", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Helper_sheets_never_clash_with_the_title()
    {
        using var workbook = Write(new ImportTemplate("Instructions", [new ImportColumn("A")]));

        Assert.Equal(["Instructions", "Instructions (2)"], workbook.Worksheets.Select(sheet => sheet.Name));
    }

    [Fact]
    public void The_exporter_names_templates()
    {
        var file = new TemplateExporter([new XlsxTemplateWriter()]).Export(Orders, DataFormat.Xlsx, "orders-import-template");

        Assert.Equal("orders-import-template.xlsx", file.FileName);
        Assert.Equal(DataFormats.XlsxContentType, file.ContentType);
    }

    private static XLWorkbook Write(ImportTemplate template) => new(new MemoryStream(Bytes(template)));

    private static byte[] Bytes(ImportTemplate template)
    {
        using var buffer = new MemoryStream();
        new XlsxTemplateWriter().Write(template, buffer);
        return buffer.ToArray();
    }
}
