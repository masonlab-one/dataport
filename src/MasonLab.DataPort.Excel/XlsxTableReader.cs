using System.Xml;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;

namespace MasonLab.DataPort.Excel;

/// <summary>
/// Reads an Excel upload's first sheet: row 1 is the header, every cell becomes invariant text, and blank rows (and rows
/// holding only formulas) are skipped but keep their numbers. A formula is kept as its text, such as <c>=SUM(A1:A3)</c>,
/// never evaluated. A workbook whose parts would expand past the limits is refused before it is opened.
/// </summary>
/// <remarks>
/// Cell text: numbers as invariant decimals (<c>1234.5</c>), dates as <c>yyyy-MM-dd</c> or <c>yyyy-MM-dd HH:mm:ss</c>,
/// booleans as <c>true</c> or <c>false</c>, errors as their code such as <c>#N/A</c>; text as typed.
/// </remarks>
public sealed class XlsxTableReader : ITableReader
{
    /// <inheritdoc />
    public DataFormat Format => DataFormat.Xlsx;

    /// <inheritdoc />
    public ImportReadResult Read(ReadOnlyMemory<byte> content, ImportLimits limits)
    {
        ArgumentNullException.ThrowIfNull(limits);
        if (content.Length > limits.MaxBytes)
        {
            return ImportReadResult.Failed(ImportReadError.TooLarge);
        }

        try
        {
            var bytes = content.ToArray();
            if (ZipGuard.ExpandsTooFar(bytes, limits))
            {
                return ImportReadResult.Failed(ImportReadError.ExpandsTooFar);
            }

            if (!HasWorkbook(bytes))
            {
                return ImportReadResult.Failed(ImportReadError.Unreadable);
            }

            using var workbook = new XLWorkbook(new MemoryStream(bytes, writable: false));
            return ImportReadResult.FromRows(Rows(workbook.Worksheets.First()), limits.MaxRows);
        }
        // A part cut short (its declared size lies) or malformed reads as broken XML or a broken package.
        catch (Exception exception) when (exception is InvalidDataException or InvalidOperationException or ArgumentException
            or FormatException or IOException or XmlException or OpenXmlPackageException or NotSupportedException)
        {
            return ImportReadResult.Failed(ImportReadError.Unreadable);
        }
    }

    // A zip without a workbook part (any other zip, or a .docx renamed) makes ClosedXML fail with a null reference.
    private static bool HasWorkbook(byte[] content)
    {
        using var document = SpreadsheetDocument.Open(new MemoryStream(content, writable: false), isEditable: false);
        return document.WorkbookPart?.Workbook?.Sheets?.HasChildren == true;
    }

    private static IEnumerable<ImportRow> Rows(IXLWorksheet sheet)
    {
        var lastColumn = sheet.LastColumnUsed()?.ColumnNumber() ?? 0;
        foreach (var row in sheet.RowsUsed())
        {
            var cells = new List<string>(lastColumn);
            var hasValue = false;
            for (var column = 1; column <= lastColumn; column++)
            {
                var cell = row.Cell(column);
                var text = CellText.Of(cell);
                cells.Add(text);
                hasValue |= !cell.HasFormula && !string.IsNullOrWhiteSpace(text);
            }

            if (hasValue)
            {
                yield return new ImportRow(row.RowNumber(), cells);
            }
        }
    }
}
