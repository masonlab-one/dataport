namespace MasonLab.DataPort;

/// <summary>Writes an <see cref="ImportTemplate"/>: the file users download, fill in and upload, in one format.</summary>
public interface ITemplateWriter
{
    /// <summary>The format this writer writes.</summary>
    DataFormat Format { get; }

    /// <summary>Writes <paramref name="importTemplate"/> to <paramref name="destination"/>, which stays open.</summary>
    void Write(ImportTemplate importTemplate, Stream destination);
}
