# Limits and safety

Uploaded files come from users, so the readers treat them as hostile; exported files are opened in spreadsheets, so
the writers never hand one a formula to run.

## Upload limits

```csharp
var limits = new ImportLimits
{
    MaxRows = 5_000,
    MaxBytes = 2 * 1024 * 1024,
};

var read = await importer.ReadAsync(stream, fileName, limits);
```

| Limit | Default | Refused as |
| --- | --- | --- |
| `MaxBytes` | 5 MB | `TooLarge`, before the file is parsed. `ReadAsync` stops copying at the limit. |
| `MaxRows` | 10,000 data rows | `TooManyRows`, without reading past the limit. |
| `MaxExpandedBytes` | 50 MB | `ExpandsTooFar`: an Excel file whose parts would expand past it in total. |
| `MaxExpansionRatio` | 100 | `ExpandsTooFar`: an Excel part that would expand more than 100 times its compressed size. |

Also set a request size limit in your web server a little above `MaxBytes`, so the upload is cut off before it reaches
your code.

## Decompression bombs

An `.xlsx` file is a zip archive, and a few kilobytes of zip can expand into gigabytes. The Excel reader reads the zip
directory first and refuses the file if the declared sizes break `MaxExpandedBytes` or `MaxExpansionRatio`, before the
workbook is opened. .NET stops each part at its declared size, so a part that lies about its size cannot expand past
it either. Ordinary workbooks stay under a ratio of 20.

```mermaid
flowchart LR
    upload[.xlsx upload] --> size{"≤ MaxBytes?"}
    size -- no --> tooLarge[TooLarge]
    size -- yes --> zip{"Zip directory:<br/>total ≤ MaxExpandedBytes and<br/>each part ≤ ratio × compressed?"}
    zip -- no --> bomb[ExpandsTooFar]
    zip -- yes --> book{Has a workbook?}
    book -- no --> unreadable[Unreadable]
    book -- yes --> open[Open and read the first sheet]
```

## Formulas in uploads

Formulas are never evaluated. A cell holding `=HYPERLINK("http://…")` or `=WEBSERVICE(…)` arrives as that text, so
nothing an uploaded workbook asks for runs on your server. If you store imported text and later export it, the export
escaping below covers it.

## Formulas in exports (CWE-1236)

A spreadsheet runs a cell that starts with `=`, `+`, `-` or `@` as a formula, and a tab or carriage return can hide
such a start. A user who saves their name as `=HYPERLINK(...)` could otherwise attack whoever opens the export.

- CSV: the cell is written as `"'=HYPERLINK(...)"`: the quote makes the spreadsheet show it as text.
- Excel: the cell is a string, never a formula, with the quote prefix so it stays text if edited.
- A signed number such as `-12.50` or `+5` is a number, not a formula, and is written as it is.

`FormulaGuard.IsFormulaLike(text)` makes the same decision, if you write other formats yourself.

---

Previous: [Import templates](import-templates.md) · Next: [Reference](../reference.md)
