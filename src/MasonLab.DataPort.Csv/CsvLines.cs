using System.Text;
using CsvHelper;

namespace MasonLab.DataPort.Csv;

/// <summary>Writes a header and rows as UTF-8 CSV with a BOM, escaping formula-like cells.</summary>
internal static class CsvLines
{
    private const char Escape = '\'';

    public static void Write(Stream destination, IReadOnlyList<string> header, IEnumerable<IReadOnlyList<string?>> rows)
    {
        using var text = new StreamWriter(destination, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true), bufferSize: 16 * 1024, leaveOpen: true);
        using var csv = CsvWriter.Create(text, CsvWriterOptions.Default, leaveOpen: true);
        foreach (var cell in header)
        {
            WriteCell(csv, cell);
        }

        csv.EndRecord();
        foreach (var row in rows)
        {
            for (var column = 0; column < header.Count; column++)
            {
                WriteCell(csv, column < row.Count ? row[column] : null);
            }

            csv.EndRecord();
        }
    }

    private static void WriteCell(CsvWriter csv, string? cell)
    {
        if (FormulaGuard.IsFormulaLike(cell))
        {
            csv.WriteField(Escape + cell, CsvQuoting.Always);
            return;
        }

        csv.WriteField(cell ?? string.Empty);
    }
}
