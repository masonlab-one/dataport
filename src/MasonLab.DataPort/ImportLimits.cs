namespace MasonLab.DataPort;

/// <summary>
/// The bounds a read keeps, so one upload never holds a request or a worker for long, nor expands into a decompression
/// bomb.
/// </summary>
public sealed record ImportLimits
{
    /// <summary>The defaults: 10,000 data rows, 5 MB files, Excel parts expanding to 50 MB at most and 100 times their size.</summary>
    public static ImportLimits Default { get; } = new();

    /// <summary>The most data rows a file may hold. Defaults to 10,000.</summary>
    public int MaxRows { get; init; } = 10_000;

    /// <summary>The largest file accepted, in bytes. Defaults to 5 MB.</summary>
    public long MaxBytes { get; init; } = 5L * 1024 * 1024;

    /// <summary>
    /// The most an Excel file's parts may expand to, in bytes, judged from the zip directory before the workbook is
    /// opened. Defaults to 50 MB.
    /// </summary>
    public long MaxExpandedBytes { get; init; } = 50L * 1024 * 1024;

    /// <summary>
    /// The most an Excel part may expand per compressed byte. Ordinary workbooks stay under 20; a decompression bomb goes
    /// far above. Defaults to 100.
    /// </summary>
    public int MaxExpansionRatio { get; init; } = 100;
}
