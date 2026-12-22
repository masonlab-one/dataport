namespace MasonLab.DataPort;

/// <summary>
/// What a column holds. Cells stay invariant text in the model; a typed format such as Excel writes them as numbers,
/// dates and booleans, and <see cref="ImportCheck"/> checks imported cells against it. CSV writes text either way.
/// </summary>
public enum ColumnType
{
    /// <summary>Any text.</summary>
    Text = 0,

    /// <summary>An invariant number such as <c>12</c> or <c>-1234.50</c>.</summary>
    Number = 1,

    /// <summary>An invariant amount, in the document's currency on export.</summary>
    Money = 2,

    /// <summary>A day, <c>yyyy-MM-dd</c>.</summary>
    Date = 3,

    /// <summary>A wall-clock time, <c>yyyy-MM-dd HH:mm:ss</c>, a trailing <c>Z</c> allowed.</summary>
    DateTime = 4,

    /// <summary>Yes or no: <c>Yes</c>, <c>No</c>, <c>true</c>, <c>false</c>, <c>1</c> or <c>0</c>, in any case.</summary>
    Boolean = 5,
}
