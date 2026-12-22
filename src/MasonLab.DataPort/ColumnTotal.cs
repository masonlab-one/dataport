namespace MasonLab.DataPort;

/// <summary>
/// What an export column's footer shows. A typed format writes one totals row when any column has a total; CSV stays
/// machine-readable and writes none. Sum and Average apply to Number and Money columns only.
/// </summary>
public enum ColumnTotal
{
    /// <summary>No footer value.</summary>
    None = 0,

    /// <summary>The sum of the column's numbers.</summary>
    Sum = 1,

    /// <summary>How many of the column's cells hold a value.</summary>
    Count = 2,

    /// <summary>The mean of the column's numbers.</summary>
    Average = 3,
}
