# Read an upload

`TableImporter` turns an uploaded CSV or Excel file into an `ImportTable`: the header, and the data rows as text with
the row numbers the user sees in the file.

## Flow

```mermaid
sequenceDiagram
    autonumber
    participant App
    participant TI as TableImporter
    participant R as Reader (CSV or Excel)

    App->>TI: ReadAsync(stream, fileName, limits)
    TI->>TI: Format from the extension (.csv or .xlsx)
    alt unknown extension
        TI-->>App: Failed(UnsupportedFormat)
    end
    TI->>TI: Copy at most MaxBytes
    alt larger than MaxBytes
        TI-->>App: Failed(TooLarge)
    end
    TI->>R: Read(bytes, limits)
    R->>R: Excel only, zip directory checked against the expansion limits
    R->>R: Rows as text, blank rows skipped, numbers kept
    R-->>TI: ImportTable, or a failed result with its error
    TI-->>App: ImportReadResult
```

## Choosing the reader

The file name's extension picks the reader, in any case: `.csv` or `.xlsx`. Any other extension, or a format you gave
no reader for, is `UnsupportedFormat`. Old `.xls` workbooks are not read; ask users to save as `.xlsx`.

`Read` takes bytes you already hold; `ReadAsync` takes the upload stream and copies at most `ImportLimits.MaxBytes`, so
an oversized upload is refused without being held in memory.

## What a table holds

- `Columns`: the first non-blank row, as typed. `ImportTable.IndexOf("email")` finds a column in any case and ignores
  surrounding spaces; `Cell(row, "Email")` returns that column's trimmed cell, or an empty string when the column is
  missing.
- `Rows`: every later row with at least one value. `ImportRow.Number` is the row's number in the file, the header
  being row 1 when it is the first line, so blank lines keep later numbers right.

### CSV

- The separator is detected: comma, semicolon, tab or pipe.
- Quoted cells may hold separators, quotes (`""`) and line breaks.
- A UTF-8 BOM is ignored. Save files as UTF-8; Excel's "CSV UTF-8" does that.
- One record may not exceed 1 MB, so a file made of one unclosed quote is refused rather than buffered.

### Excel

- The first sheet is read; other sheets are ignored.
- Every cell becomes invariant text, whatever its display format:

| Cell holds | Text |
| --- | --- |
| Text | As typed |
| Number (any format, currency included) | Invariant decimal: `1234.5` |
| Date | `2026-12-31`, or `2026-12-31 18:30:00` when it has a time |
| TRUE or FALSE | `true` or `false` |
| Time | `18:30:00` |
| Error | Its code, such as `#N/A` |
| Formula | Its text with `=`, such as `=B2*C2`. Never evaluated. |

- A row whose only filled cells are formulas reads as blank, so a template's prepared formula rows are not imported.

## Read errors

| Error | When |
| --- | --- |
| `UnsupportedFormat` | The extension is not `.csv` or `.xlsx`, or no reader for it was given. |
| `TooLarge` | The file is larger than `MaxBytes` (5 MB by default). |
| `ExpandsTooFar` | An Excel file's parts would expand past `MaxExpandedBytes` or `MaxExpansionRatio`. |
| `Unreadable` | The file is broken, or is not the format its name says (a renamed `.docx`, a CSV saved as Excel). |
| `Empty` | No header, or a header and no data rows. |
| `TooManyRows` | More than `MaxRows` data rows (10,000 by default). |

Reading never throws for a bad file; it throws only for a programming mistake, such as a null argument.

---

Previous: [Getting started](../getting-started.md) · Next: [Check rows](check-rows.md)
