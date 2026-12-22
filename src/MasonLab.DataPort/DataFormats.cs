namespace MasonLab.DataPort;

/// <summary>The file extension and content type of each <see cref="DataFormat"/>, and the format a file name has.</summary>
public static class DataFormats
{
    /// <summary>The content type of a CSV file.</summary>
    public const string CsvContentType = "text/csv";

    /// <summary>The content type of an Excel workbook.</summary>
    public const string XlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    /// <summary>The extension of <paramref name="format"/>, with its dot: <c>.csv</c> or <c>.xlsx</c>.</summary>
    public static string Extension(DataFormat format) => format switch
    {
        DataFormat.Csv => ".csv",
        DataFormat.Xlsx => ".xlsx",
        _ => throw new ArgumentOutOfRangeException(nameof(format), format, "Unknown format."),
    };

    /// <summary>The content type of <paramref name="format"/>.</summary>
    public static string ContentType(DataFormat format) => format switch
    {
        DataFormat.Csv => CsvContentType,
        DataFormat.Xlsx => XlsxContentType,
        _ => throw new ArgumentOutOfRangeException(nameof(format), format, "Unknown format."),
    };

    /// <summary>The format a file name's extension names, in any case; null for any other extension.</summary>
    public static DataFormat? FromFileName(string fileName)
    {
        ArgumentNullException.ThrowIfNull(fileName);
        var extension = Path.GetExtension(fileName);
        if (string.Equals(extension, ".csv", StringComparison.OrdinalIgnoreCase))
        {
            return DataFormat.Csv;
        }

        return string.Equals(extension, ".xlsx", StringComparison.OrdinalIgnoreCase) ? DataFormat.Xlsx : null;
    }
}
