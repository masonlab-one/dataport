namespace MasonLab.DataPort;

/// <summary>A column of an <see cref="ExportDocument"/>: its header, its type and its footer.</summary>
/// <param name="Name">The header text.</param>
public sealed record ExportColumn(string Name)
{
    /// <summary>What the column's cells hold. Defaults to <see cref="ColumnType.Text"/>.</summary>
    public ColumnType Type { get; init; } = ColumnType.Text;

    /// <summary>What the column's footer shows. Defaults to <see cref="ColumnTotal.None"/>.</summary>
    public ColumnTotal Total { get; init; } = ColumnTotal.None;

    /// <summary>A text column named <paramref name="name"/>.</summary>
    public static implicit operator ExportColumn(string name) => new(name);

    /// <summary>A text column named <paramref name="name"/>.</summary>
    public static ExportColumn FromString(string name) => new(name);
}
