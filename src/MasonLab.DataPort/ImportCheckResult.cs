namespace MasonLab.DataPort;

/// <summary>What <see cref="ImportCheck.Run"/> found: the rows that can be imported, and the errors of the rest.</summary>
/// <param name="ValidRows">The rows without errors, in file order.</param>
/// <param name="Errors">The first errors, up to the limit the check was given.</param>
/// <param name="ErrorCount">Every error found, kept or not.</param>
/// <param name="InvalidRowCount">How many rows have at least one error.</param>
public sealed record ImportCheckResult(
    IReadOnlyList<ImportRow> ValidRows,
    IReadOnlyList<ImportRowError> Errors,
    int ErrorCount,
    int InvalidRowCount)
{
    /// <summary>Whether every row, and the header, passed.</summary>
    public bool Passed => ErrorCount == 0;
}
