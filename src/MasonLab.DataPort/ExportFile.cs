namespace MasonLab.DataPort;

/// <summary>A written file: its bytes, with the content type and file name its format gives them.</summary>
/// <param name="Content">The file's bytes.</param>
/// <param name="ContentType">The content type, such as <c>text/csv</c>.</param>
/// <param name="FileName">The file name, its extension included.</param>
public sealed record ExportFile(byte[] Content, string ContentType, string FileName);
