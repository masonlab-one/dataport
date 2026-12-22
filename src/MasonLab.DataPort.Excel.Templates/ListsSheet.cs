using ClosedXML.Excel;

namespace MasonLab.DataPort.Excel.Templates;

/// <summary>A hidden sheet holding dropdown lists too long for Excel's inline list, one column per list.</summary>
internal sealed class ListsSheet(XLWorkbook workbook, string name)
{
    private IXLWorksheet? sheet;
    private int columns;

    public IXLRange Add(IReadOnlyList<string> choices)
    {
        sheet ??= workbook.AddWorksheet(name);
        columns++;
        for (var row = 0; row < choices.Count; row++)
        {
            XlsxCells.WriteText(sheet.Cell(row + 1, columns), choices[row]);
        }

        return sheet.Range(1, columns, choices.Count, columns);
    }

    public void Finish() => sheet?.Hide();
}
