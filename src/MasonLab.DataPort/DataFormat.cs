namespace MasonLab.DataPort;

/// <summary>A file format that tables are read from or written to.</summary>
public enum DataFormat
{
    /// <summary>Comma-separated values, <c>.csv</c>.</summary>
    Csv = 0,

    /// <summary>An Excel workbook, <c>.xlsx</c>.</summary>
    Xlsx = 1,

    /// <summary>A printable report, <c>.pdf</c>. Written only: no reader reads one.</summary>
    Pdf = 2,
}
