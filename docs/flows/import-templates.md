# Import templates

A template is the file users download, fill in and upload. Both template writers build it from the same
`ImportColumn` list that the [checks](check-rows.md) use.

## Flow

```mermaid
sequenceDiagram
    autonumber
    actor User
    participant App
    participant TX as TemplateExporter
    participant TI as TableImporter

    User->>App: Download template
    App->>TX: Export(ImportTemplate, Xlsx, "users-import-template")
    TX-->>User: users-import-template.xlsx
    User->>User: Fill in rows (dropdowns and checks help)
    User->>App: Upload the file
    App->>TI: ReadAsync(...)
    TI-->>App: ImportTable (formula-only rows skipped)
    App->>App: ImportCheck.Run(table, same columns)
```

## Describing the template

```csharp
var template = new ImportTemplate(
    "Orders",
    [
        new ImportColumn("Code") { Required = true, Example = "00123", Note = "Keep leading zeros." },
        new ImportColumn("Status") { Choices = ["Open", "Closed"], Example = "Open" },
        new ImportColumn("Quantity") { Type = ColumnType.Number, Required = true, Example = "2" },
        new ImportColumn("Unit price") { Type = ColumnType.Money, Example = "150.50" },
        new ImportColumn("Total") { Type = ColumnType.Money, Formula = "={Quantity}*{Unit price}" },
        new ImportColumn("Ordered") { Type = ColumnType.Date, Example = "2026-12-31" },
    ])
{
    PreparedRows = 1000,
    IncludeExample = true,
    Instructions = "One row per order. Keep the header row as it is.",
};
```

## The Excel template

| Part | What it does |
| --- | --- |
| Header | Bold and frozen. Required columns have a yellow fill; calculated columns a grey one. |
| Header notes | A comment on the header cell: "Required.", "Calculated for you; not imported." and the column's `Note`. |
| Input hints | Clicking a cell shows the column's `Note`. |
| Dropdowns | Columns with `Choices`, and Boolean columns (Yes, No). Lists longer than Excel's 255-character limit, or with commas, are kept on a hidden `Lists` sheet. |
| Type checks | Number and Money columns accept numbers only; Date and DateTime columns dates only. A wrong value is refused as it is typed. |
| Text columns | Formatted as text, so codes and phone numbers keep their leading zeros. |
| Calculated columns | Each `{Name}` in `Formula` becomes that column's cell in the same row: `={Quantity}*{Unit price}` is `C2*D2` on row 2, wrapped as `=IF(COUNTA(C2,D2)=0,"",C2*D2)` so empty rows show nothing. Filled down the prepared rows. |
| Example row | Row 2 holds each column's `Example`, typed (a number as a number, a date as a date). |
| Instructions sheet | Your `Instructions` text, then one line per column: name, required, type, allowed values, note, example. |

Dropdowns, checks and formulas cover the first `PreparedRows` rows below the header (1,000 by default). A formula that
names a column the template doesn't have throws `ArgumentException` when the template is written, so the mistake shows
up in your tests, not in a user's download.

## The CSV template

The header and, with `IncludeExample`, the example row. Calculated columns are left out, since a CSV file holds no
formulas. Dropdowns, notes and checks need the Excel template.

## Reading a filled-in template

- The importer reads the first sheet; the Instructions and Lists sheets are ignored.
- Rows holding only the prepared formulas read as blank and are skipped.
- Calculated columns arrive as their formula text, and `ImportCheck` skips them, so they never fail a check. Compute
  them again on the server if you need the value.
- **The example row is data.** If the user leaves it in, it is imported like any other row. Set `IncludeExample` to
  false, or tell users in `Instructions` to replace it, if that matters.

---

Previous: [Export a table](export-a-table.md) · Next: [Limits and safety](limits-and-safety.md)
