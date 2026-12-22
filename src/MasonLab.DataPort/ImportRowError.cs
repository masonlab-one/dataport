namespace MasonLab.DataPort;

/// <summary>Why one cell, or a whole row (no column), cannot be imported.</summary>
/// <param name="Row">The row's number in the file; the header is row 1.</param>
/// <param name="Column">The column's header; null for an error about the whole row.</param>
/// <param name="Code">A stable code, such as <see cref="ImportErrorCodes.Required"/>, to translate or test against.</param>
/// <param name="Message">The English message.</param>
public sealed record ImportRowError(int Row, string? Column, string Code, string Message);
