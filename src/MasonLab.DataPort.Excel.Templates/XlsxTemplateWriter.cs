using ClosedXML.Excel;

namespace MasonLab.DataPort.Excel.Templates;

/// <summary>
/// Writes an Excel import template. The first sheet is the one an import reads: a frozen header (required columns
/// highlighted, each note shown as the header's comment), an optional example row, then
/// <see cref="ImportTemplate.PreparedRows"/> rows where dropdowns and type checks apply as the user types and
/// calculated columns hold their formulas. A second sheet, Instructions, lists every column.
/// </summary>
public sealed class XlsxTemplateWriter : ITemplateWriter
{
    private const string GuideSheet = "Instructions";
    private const string ListsSheet = "Lists";

    // Excel keeps an inline dropdown list to 255 characters; longer lists go on the hidden Lists sheet.
    private const int MaxInlineList = 255;

    private static readonly XLColor RequiredFill = XLColor.FromHtml("#FFF2CC");
    private static readonly XLColor ComputedFill = XLColor.FromHtml("#EDEDED");

    /// <inheritdoc />
    public DataFormat Format => DataFormat.Xlsx;

    /// <inheritdoc />
    public void Write(ImportTemplate importTemplate, Stream destination)
    {
        ArgumentNullException.ThrowIfNull(importTemplate);
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentOutOfRangeException.ThrowIfNegative(importTemplate.PreparedRows);
        var columns = importTemplate.Columns;
        var formulas = TemplateFormulas.Compile(columns);

        using var workbook = new XLWorkbook();
        var dataName = SheetNames.From(importTemplate.Title, "Data");
        var sheet = workbook.AddWorksheet(dataName);
        var lists = new ListsSheet(workbook, Unique(ListsSheet, dataName));
        var firstRow = 2;
        var lastRow = firstRow + Math.Max(importTemplate.PreparedRows, importTemplate.IncludeExample ? 1 : 0) - 1;

        for (var index = 0; index < columns.Count; index++)
        {
            var column = columns[index];
            var number = index + 1;
            WriteHeader(sheet.Cell(1, number), column);
            if (lastRow >= firstRow)
            {
                var range = sheet.Range(firstRow, number, lastRow, number);
                if (column.IsComputed)
                {
                    for (var row = firstRow; row <= lastRow; row++)
                    {
                        sheet.Cell(row, number).FormulaA1 = formulas[index](row);
                    }

                    range.Style.Fill.BackgroundColor = ComputedFill;
                }
                else
                {
                    Prepare(range, column, lists);
                }

                ApplyFormat(range, column.Type);
            }

            sheet.Column(number).Width = Width(column);
        }

        if (importTemplate.IncludeExample)
        {
            for (var index = 0; index < columns.Count; index++)
            {
                if (!columns[index].IsComputed && columns[index].Example is { Length: > 0 } example)
                {
                    XlsxCells.Write(sheet.Cell(firstRow, index + 1), example, columns[index].Type);
                }
            }
        }

        if (columns.Count > 0)
        {
            sheet.SheetView.FreezeRows(1);
        }

        WriteGuide(workbook.AddWorksheet(Unique(GuideSheet, dataName)), importTemplate);
        lists.Finish();
        sheet.SetTabActive();
        workbook.SaveAs(destination);
    }

    private static void WriteHeader(IXLCell cell, ImportColumn column)
    {
        XlsxCells.WriteText(cell, column.Name);
        cell.Style.Font.Bold = true;
        if (column.Required)
        {
            cell.Style.Fill.BackgroundColor = RequiredFill;
        }
        else if (column.IsComputed)
        {
            cell.Style.Fill.BackgroundColor = ComputedFill;
        }

        var note = TemplateText.HeaderNote(column);
        if (note.Length > 0)
        {
            cell.GetComment().AddText(note);
        }
    }

    // Dropdowns and type checks on the prepared rows: Excel refuses a value that breaks them as it is typed.
    private static void Prepare(IXLRange range, ImportColumn column, ListsSheet lists)
    {
        var choices = column.Type == ColumnType.Boolean && column.Choices.Count == 0 ? ["Yes", "No"] : column.Choices;
        if (choices.Count > 0)
        {
            var validation = range.CreateDataValidation();
            var inline = string.Join(",", choices);
            if (inline.Length <= MaxInlineList && !choices.Any(choice => choice.Contains(',', StringComparison.Ordinal) || choice.Contains('"', StringComparison.Ordinal)))
            {
                validation.List($"\"{inline}\"", true);
            }
            else
            {
                validation.List(lists.Add(choices), true);
            }

            Explain(validation, column, "Pick a value from the list.");
            return;
        }

        switch (column.Type)
        {
            case ColumnType.Number or ColumnType.Money:
                var number = range.CreateDataValidation();
                number.Decimal.Between(-1e15, 1e15);
                Explain(number, column, "Enter a number.");
                break;
            case ColumnType.Date or ColumnType.DateTime:
                var date = range.CreateDataValidation();
                date.Date.Between(new DateTime(1900, 1, 1, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(9999, 12, 31, 0, 0, 0, DateTimeKind.Unspecified));
                Explain(date, column, column.Type == ColumnType.Date ? "Enter a date, such as 2026-12-31." : "Enter a date and time, such as 2026-12-31 18:30.");
                break;
            default:
                if (column.Note is { Length: > 0 })
                {
                    Explain(range.CreateDataValidation(), column, error: null);
                }

                break;
        }
    }

    private static void Explain(IXLDataValidation validation, ImportColumn column, string? error)
    {
        if (column.Note is { Length: > 0 } note)
        {
            validation.ShowInputMessage = true;
            validation.InputTitle = TemplateText.Cut(column.Name, 32);
            validation.InputMessage = TemplateText.Cut(note, 255);
        }

        if (error is not null)
        {
            validation.ShowErrorMessage = true;
            validation.ErrorStyle = XLErrorStyle.Stop;
            validation.ErrorTitle = TemplateText.Cut(column.Name, 32);
            validation.ErrorMessage = error;
        }
    }

    // Text columns are formatted as text, so codes such as 00123 keep their leading zeros.
    private static void ApplyFormat(IXLRange range, ColumnType type) =>
        range.Style.NumberFormat.Format = type switch
        {
            ColumnType.Number => "General",
            ColumnType.Money => XlsxCells.DecimalFormat,
            ColumnType.Date => XlsxCells.DateFormat,
            ColumnType.DateTime => XlsxCells.DateTimeFormat,
            ColumnType.Boolean => "General",
            _ => "@",
        };

    private static double Width(ImportColumn column)
    {
        var longest = new[] { column.Name.Length + 2, (column.Example?.Length ?? 0) + 2, column.Choices.Select(choice => choice.Length + 4).DefaultIfEmpty(0).Max() }.Max();
        return Math.Clamp(longest, 12, 50);
    }

    private static void WriteGuide(IXLWorksheet guide, ImportTemplate importTemplate)
    {
        var row = 1;
        if (importTemplate.Instructions is { Length: > 0 } instructions)
        {
            var text = guide.Cell(row, 1);
            text.Value = instructions;
            text.Style.Alignment.WrapText = true;
            guide.Range(row, 1, row, 6).Merge();
            guide.Row(row).Height = Math.Clamp(15 * (1 + (instructions.Length / 100)), 15, 300);
            row += 2;
        }

        string[] headings = ["Column", "Required", "Type", "Allowed values", "Note", "Example"];
        for (var index = 0; index < headings.Length; index++)
        {
            var cell = guide.Cell(row, index + 1);
            cell.Value = headings[index];
            cell.Style.Font.Bold = true;
        }

        foreach (var column in importTemplate.Columns)
        {
            row++;
            XlsxCells.WriteText(guide.Cell(row, 1), column.Name);
            guide.Cell(row, 2).Value = TemplateText.Requirement(column);
            guide.Cell(row, 3).Value = TemplateText.TypeName(column.Type);
            XlsxCells.WriteText(guide.Cell(row, 4), string.Join(", ", column.Choices));
            XlsxCells.WriteText(guide.Cell(row, 5), column.IsComputed ? TemplateText.Join(column.Note, TemplateText.ComputedNote) : column.Note);
            XlsxCells.WriteText(guide.Cell(row, 6), column.Example);
        }

        guide.Column(1).Width = 24;
        guide.Columns(2, 3).Width = 12;
        guide.Columns(4, 5).Width = 40;
        guide.Column(6).Width = 20;
        guide.Columns(4, 5).Style.Alignment.WrapText = true;
    }

    private static string Unique(string name, string taken) =>
        string.Equals(name, taken, StringComparison.OrdinalIgnoreCase) ? name + " (2)" : name;
}
