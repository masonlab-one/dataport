namespace MasonLab.DataPort.Pdf;

/// <summary>The lines a report prints above its title: who it is for, and a note such as when it was generated.</summary>
/// <param name="Publisher">The first line, such as the organization or app name; null prints none.</param>
/// <param name="Note">The line under the title, such as <c>Generated 23/12/2026 14:05 (UTC)</c>; null prints none.</param>
public sealed record PdfReportHeading(string? Publisher, string? Note);
