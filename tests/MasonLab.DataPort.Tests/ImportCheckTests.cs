namespace MasonLab.DataPort.Tests;

public sealed class ImportCheckTests
{
    private static readonly ImportColumn[] Columns =
    [
        new("Email") { Required = true },
        new("Role") { Choices = ["Admin", "Member"] },
        new("Joined") { Type = ColumnType.Date },
        new("Active") { Type = ColumnType.Boolean },
        new("Credit") { Type = ColumnType.Money },
        new("Label") { Required = true, Formula = "={Email}" },
    ];

    [Fact]
    public void A_missing_required_column_stops_at_the_header()
    {
        var table = new ImportTable(["Role"], [new ImportRow(2, ["Admin"])]);

        var result = ImportCheck.Run(table, Columns);

        var error = Assert.Single(result.Errors);
        Assert.Equal((1, "Email", ImportErrorCodes.MissingColumn), (error.Row, error.Column, error.Code));
        Assert.Empty(result.ValidRows);
    }

    [Fact]
    public void Cells_are_checked_for_presence_type_and_choice()
    {
        var table = new ImportTable(
            ["email", "ROLE", "Joined", "Active", "Credit"],
            [
                new ImportRow(2, ["a@example.com", "admin", "2026-01-31", "Yes", "-10.5"]),
                new ImportRow(3, ["", "Owner", "31/01/2026", "maybe", "ten"]),
                new ImportRow(5, ["b@example.com", "", "", "", ""]),
            ]);

        var result = ImportCheck.Run(table, Columns);

        Assert.Equal([2, 5], result.ValidRows.Select(row => row.Number));
        Assert.Equal(
            [ImportErrorCodes.Required, ImportErrorCodes.NotAChoice, ImportErrorCodes.NotADate, ImportErrorCodes.NotABoolean, ImportErrorCodes.NotANumber],
            result.Errors.Select(error => error.Code));
        Assert.All(result.Errors, error => Assert.Equal(3, error.Row));
        Assert.Equal(1, result.InvalidRowCount);
        Assert.False(result.Passed);
    }

    [Fact]
    public void The_validator_sees_only_rows_whose_cells_passed_in_file_order()
    {
        var table = new ImportTable(
            ["Email"],
            [new ImportRow(2, ["a@example.com"]), new ImportRow(3, [""]), new ImportRow(4, ["a@example.com"])]);
        var validator = new DuplicateEmails();

        var result = ImportCheck.Run(table, Columns, validator);

        Assert.Equal([2, 4], validator.Seen);
        Assert.Equal([2], result.ValidRows.Select(row => row.Number));
        Assert.Equal(["Required", "Duplicate"], result.Errors.Select(error => error.Code));
    }

    [Fact]
    public void Errors_past_the_limit_are_counted_but_not_kept()
    {
        var table = new ImportTable(["Email"], [.. Enumerable.Range(2, 50).Select(number => new ImportRow(number, [""]))]);

        var result = ImportCheck.Run(table, Columns, maxErrors: 10);

        Assert.Equal(10, result.Errors.Count);
        Assert.Equal(50, result.ErrorCount);
        Assert.Equal(50, result.InvalidRowCount);
    }

    private sealed class DuplicateEmails : IImportRowValidator
    {
        private readonly HashSet<string> emails = new(StringComparer.OrdinalIgnoreCase);

        public List<int> Seen { get; } = [];

        public IReadOnlyList<ImportRowError> Validate(ImportTable table, ImportRow row)
        {
            Seen.Add(row.Number);
            var email = table.Cell(row, "Email");
            return emails.Add(email) ? [] : [new ImportRowError(row.Number, "Email", "Duplicate", "Already in this file.")];
        }
    }
}
