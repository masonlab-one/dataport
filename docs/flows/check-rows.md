# Check rows

`ImportCheck.Run` checks a read table against its columns before anything is written, and returns the rows that can be
imported with the errors of the rest.

## Flow

```mermaid
flowchart TD
    start([ImportCheck.Run]) --> header{Every required column<br/>in the header?}
    header -- no --> stop[MissingColumn errors on row 1<br/>no rows checked]
    header -- yes --> row[Next row]
    row --> cells[Cell checks:<br/>Required, type, choices]
    cells --> passed{Cells passed?}
    passed -- yes --> validator[Your IImportRowValidator]
    passed -- no --> invalid[Row is invalid]
    validator --> ok{Any errors?}
    ok -- no --> valid[Row is valid]
    ok -- yes --> invalid
    valid --> more{More rows?}
    invalid --> more
    more -- yes --> row
    more -- no --> result([ImportCheckResult])
```

## Cell checks

Computed columns (those with a `Formula`) are skipped. For every other column:

| Check | Error code | Fails when |
| --- | --- | --- |
| Required | `Required` | `Required` is set and the trimmed cell is empty. |
| Number, Money | `NotANumber` | The cell is not an invariant number: `12`, `-1234.50`, `1,234.5`. |
| Date | `NotADate` | The cell is not `yyyy-MM-dd`. |
| DateTime | `NotADateTime` | The cell is not `yyyy-MM-dd HH:mm:ss` (a `T`, a trailing `Z`, or no seconds are fine). |
| Boolean | `NotABoolean` | The cell is not Yes, No, true, false, 1 or 0, in any case. |
| Choices | `NotAChoice` | `Choices` is not empty and the cell matches none of them, in any case. |

An empty optional cell passes. Excel cells reach the check already as invariant text, so a date Excel recognised passes
whatever its display format.

Each error has the row number, the column header, the code and an English message. Translate by code if your app
shows another language.

## Your validator

Implement `IImportRowValidator` for lookups, duplicates and business rules. It is called once per row, in file order,
only for rows whose cells passed, so it may parse cells without checking them again and may remember earlier rows:

```csharp
sealed class UserRowValidator(IReadOnlySet<string> existingEmails) : IImportRowValidator
{
    private readonly HashSet<string> seen = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<ImportRowError> Validate(ImportTable table, ImportRow row)
    {
        var email = table.Cell(row, "Email");
        if (existingEmails.Contains(email))
        {
            return [new ImportRowError(row.Number, "Email", "EmailTaken", $"{email} already has an account.")];
        }

        return seen.Add(email) ? [] : [new ImportRowError(row.Number, "Email", "Duplicate", $"{email} is in the file twice.")];
    }
}
```

Load what the validator checks against once, before the run, not per row.

## The result

| Member | Holds |
| --- | --- |
| `ValidRows` | The rows without errors, in file order. |
| `Errors` | The first errors, up to `maxErrors` (200 by default). |
| `ErrorCount` | Every error found, kept or not. |
| `InvalidRowCount` | How many rows have at least one error. |
| `Passed` | Whether there were no errors at all. |

Most apps import only when `Passed` is true and write every row in one transaction, so a file is imported whole or
not at all. To import the good rows and report the rest, write `ValidRows` instead.

---

Previous: [Read an upload](read-an-upload.md) · Next: [Export a table](export-a-table.md)
