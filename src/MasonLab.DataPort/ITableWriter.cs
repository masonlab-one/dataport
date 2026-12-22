namespace MasonLab.DataPort;

/// <summary>Writes an <see cref="ExportDocument"/> in one format.</summary>
public interface ITableWriter
{
    /// <summary>The format this writer writes.</summary>
    DataFormat Format { get; }

    /// <summary>Writes <paramref name="document"/> to <paramref name="destination"/>, which stays open.</summary>
    void Write(ExportDocument document, Stream destination);
}
