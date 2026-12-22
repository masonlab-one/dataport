namespace MasonLab.DataPort;

/// <summary>
/// Checks a read table against its columns before anything is written: the header has every required column, then each
/// row has its required cells, cells parse as their column's type and sit among its choices, and the application's
/// <see cref="IImportRowValidator"/> passes. Computed columns are skipped.
/// </summary>
public static class ImportCheck
{
    /// <summary>The errors kept by default; the counts still cover every row.</summary>
    public const int DefaultMaxErrors = 200;

    /// <summary>
    /// Checks <paramref name="table"/>. A missing required column stops the check at the header. The validator sees
    /// only rows whose cells passed, so it may parse them without checking again.
    /// </summary>
    public static ImportCheckResult Run(
        ImportTable table,
        IReadOnlyList<ImportColumn> columns,
        IImportRowValidator? validator = null,
        int maxErrors = DefaultMaxErrors)
    {
        ArgumentNullException.ThrowIfNull(table);
        ArgumentNullException.ThrowIfNull(columns);
        ArgumentOutOfRangeException.ThrowIfNegative(maxErrors);

        var errors = new ErrorList(maxErrors);
        var read = columns.Where(column => !column.IsComputed).Select(column => (Column: column, Index: table.IndexOf(column.Name))).ToList();
        foreach (var (column, _) in read.Where(entry => entry.Index < 0 && entry.Column.Required))
        {
            errors.Add(new ImportRowError(1, column.Name, ImportErrorCodes.MissingColumn, $"The column '{column.Name}' is missing."));
        }

        if (errors.Count > 0)
        {
            return new ImportCheckResult([], errors.Kept, errors.Count, 0);
        }

        List<ImportRow> valid = [];
        var invalidRows = 0;
        foreach (var row in table.Rows)
        {
            var before = errors.Count;
            foreach (var (column, index) in read)
            {
                if (CheckCell(row, column, row.Cell(index)) is { } error)
                {
                    errors.Add(error);
                }
            }

            if (errors.Count == before && validator is not null)
            {
                foreach (var error in validator.Validate(table, row))
                {
                    errors.Add(error);
                }
            }

            if (errors.Count == before)
            {
                valid.Add(row);
            }
            else
            {
                invalidRows++;
            }
        }

        return new ImportCheckResult(valid, errors.Kept, errors.Count, invalidRows);
    }

    private static ImportRowError? CheckCell(ImportRow row, ImportColumn column, string cell)
    {
        if (cell.Length == 0)
        {
            return column.Required ? Error(row, column, ImportErrorCodes.Required, $"'{column.Name}' is required.") : null;
        }

        if (!CellParser.Fits(cell, column.Type))
        {
            return column.Type switch
            {
                ColumnType.Date => Error(row, column, ImportErrorCodes.NotADate, $"'{column.Name}' must be a date like 2026-12-31."),
                ColumnType.DateTime => Error(row, column, ImportErrorCodes.NotADateTime, $"'{column.Name}' must be a date and time like 2026-12-31 18:30:00."),
                ColumnType.Boolean => Error(row, column, ImportErrorCodes.NotABoolean, $"'{column.Name}' must be Yes or No."),
                _ => Error(row, column, ImportErrorCodes.NotANumber, $"'{column.Name}' must be a number."),
            };
        }

        if (column.Choices.Count > 0 && !column.Choices.Any(choice => string.Equals(choice.Trim(), cell, StringComparison.OrdinalIgnoreCase)))
        {
            return Error(row, column, ImportErrorCodes.NotAChoice, $"'{column.Name}' must be one of: {string.Join(", ", column.Choices)}.");
        }

        return null;
    }

    private static ImportRowError Error(ImportRow row, ImportColumn column, string code, string message) =>
        new(row.Number, column.Name, code, message);
}
