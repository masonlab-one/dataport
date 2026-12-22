namespace MasonLab.DataPort;

/// <summary>One data row: its row number in the file (the header is row 1) and its cells as text.</summary>
/// <param name="Number">The row's number in the file, so errors point at the line or row the user sees.</param>
/// <param name="Cells">The cells, by column position.</param>
public sealed record ImportRow(int Number, IReadOnlyList<string> Cells)
{
    /// <summary>The trimmed cell at <paramref name="column"/>; empty for a missing column or cell.</summary>
    public string Cell(int column) => column >= 0 && column < Cells.Count ? Cells[column].Trim() : string.Empty;
}
