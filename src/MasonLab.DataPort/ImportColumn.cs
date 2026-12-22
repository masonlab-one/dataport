namespace MasonLab.DataPort;

/// <summary>
/// A column an import reads, and its template column: header, whether every row needs it, its type, its allowed
/// values, a sample value and a note for the person filling it in.
/// </summary>
/// <param name="Name">The header text, matched in any case on import.</param>
public sealed record ImportColumn(string Name)
{
    /// <summary>Whether every row must fill it, and the header must have it.</summary>
    public bool Required { get; init; }

    /// <summary>What its cells hold; <see cref="ImportCheck"/> rejects a cell that does not parse as it.</summary>
    public ColumnType Type { get; init; } = ColumnType.Text;

    /// <summary>The values allowed, matched in any case; empty allows any. An Excel template offers them as a dropdown.</summary>
    public IReadOnlyList<string> Choices { get; init; } = [];

    /// <summary>A sample value for the template's example row.</summary>
    public string? Example { get; init; }

    /// <summary>A short hint for the person filling the template in; Excel shows it as the header's note.</summary>
    public string? Note { get; init; }

    /// <summary>
    /// An Excel formula that fills the column in the template, such as <c>={Quantity}*{Unit price}</c>, where each
    /// <c>{Name}</c> is that column's cell in the same row. A formula column helps the person filling the file in; an
    /// import never reads it, and the CSV template leaves it out.
    /// </summary>
    public string? Formula { get; init; }

    /// <summary>Whether the column is computed by <see cref="Formula"/>, so imports skip it.</summary>
    public bool IsComputed => !string.IsNullOrWhiteSpace(Formula);
}
