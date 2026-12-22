namespace MasonLab.DataPort;

/// <summary>The file users download, fill in and upload: its title and columns, and what the writer adds to help.</summary>
/// <param name="Title">The sheet name in Excel.</param>
/// <param name="Columns">The columns, in order.</param>
public sealed record ImportTemplate(string Title, IReadOnlyList<ImportColumn> Columns)
{
    /// <summary>
    /// Whether row 2 holds each column's <see cref="ImportColumn.Example"/>. Defaults to true. The example row is data
    /// like any other, so an upload that keeps it imports it.
    /// </summary>
    public bool IncludeExample { get; init; } = true;

    /// <summary>
    /// How many rows below the header an Excel template prepares: formula columns are filled and dropdowns and type
    /// checks apply down to it. Defaults to 1,000. A row holding only formulas reads as blank.
    /// </summary>
    public int PreparedRows { get; init; } = 1_000;

    /// <summary>Text for the Excel template's Instructions sheet, above its list of columns; null leaves it out.</summary>
    public string? Instructions { get; init; }
}
