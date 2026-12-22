namespace MasonLab.DataPort;

/// <summary>
/// An application's own checks on one row, after <see cref="ImportCheck"/> has found its cells present and well typed:
/// lookups, duplicates and business rules. Called once per row, in file order, so it may remember earlier rows.
/// </summary>
public interface IImportRowValidator
{
    /// <summary>The row's errors; empty when it can be imported.</summary>
    IReadOnlyList<ImportRowError> Validate(ImportTable table, ImportRow row);
}
