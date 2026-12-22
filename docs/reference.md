# Reference

Every public type, by package. All types live in the namespace of their package.

## MasonLab.DataPort

### Entry points

| Type | Member | What it does |
| --- | --- | --- |
| `TableImporter` | `TableImporter(IEnumerable<ITableReader>)` | One reader per format. |
| | `Formats` | The formats an upload may be in. |
| | `Read(ReadOnlyMemory<byte>, string fileName, ImportLimits? = null)` | Reads bytes as the format the extension names. |
| | `ReadAsync(Stream, string fileName, ImportLimits? = null, CancellationToken = default)` | Copies at most `MaxBytes`, then reads. |
| `TableExporter` | `TableExporter(IEnumerable<ITableWriter>)` | One writer per format. |
| | `Export(ExportDocument, DataFormat, string baseName)` | Returns an `ExportFile` named `baseName` plus the extension. Throws `NotSupportedException` for a format without a writer. |
| `TemplateExporter` | `TemplateExporter(IEnumerable<ITemplateWriter>)` | One template writer per format. |
| | `Export(ImportTemplate, DataFormat, string baseName)` | As `TableExporter.Export`, for templates. |

### Contracts

| Interface | Members |
| --- | --- |
| `ITableReader` | `DataFormat Format`; `ImportReadResult Read(ReadOnlyMemory<byte> content, ImportLimits limits)`: never throws for a bad file. |
| `ITableWriter` | `DataFormat Format`; `void Write(ExportDocument document, Stream destination)`: leaves the stream open. |
| `ITemplateWriter` | `DataFormat Format`; `void Write(ImportTemplate importTemplate, Stream destination)`: leaves the stream open. |
| `IImportRowValidator` | `IReadOnlyList<ImportRowError> Validate(ImportTable table, ImportRow row)`: called in file order for rows whose cells passed. |

### Formats

| Type | Members |
| --- | --- |
| `DataFormat` | `Csv` (0), `Xlsx` (1). |
| `DataFormats` | `CsvContentType` (`text/csv`), `XlsxContentType`, `Extension(format)`, `ContentType(format)`, `FromFileName(fileName)` (null for other extensions). |

### Import

| Type | Members |
| --- | --- |
| `ImportLimits` | `MaxRows` (10,000), `MaxBytes` (5 MB), `MaxExpandedBytes` (50 MB), `MaxExpansionRatio` (100), static `Default`. |
| `ImportReadResult` | `Table`, `Error`, `Succeeded`; static `Of(table)`, `Failed(error)`, `FromRows(rows, maxRows)` (first row is the header). |
| `ImportReadError` | `Empty`, `TooManyRows`, `TooLarge`, `ExpandsTooFar`, `Unreadable`, `UnsupportedFormat`. |
| `ImportTable` | `Columns`, `Rows`, `IndexOf(name)` (any case, trimmed; -1 when absent), `Cell(row, columnName)`. |
| `ImportRow` | `Number` (the file's row number), `Cells`, `Cell(index)` (trimmed; empty when missing). |
| `ImportColumn` | `Name`, `Required`, `Type`, `Choices`, `Example`, `Note`, `Formula`, `IsComputed`. |
| `ImportCheck` | `Run(table, columns, validator = null, maxErrors = 200)`; `DefaultMaxErrors` (200). |
| `ImportCheckResult` | `ValidRows`, `Errors`, `ErrorCount`, `InvalidRowCount`, `Passed`. |
| `ImportRowError` | `Row`, `Column` (null for the whole row), `Code`, `Message`. |
| `ImportErrorCodes` | `MissingColumn`, `Required`, `NotANumber`, `NotADate`, `NotADateTime`, `NotABoolean`, `NotAChoice`. Each value equals its name. |

### Export

| Type | Members |
| --- | --- |
| `ExportDocument` | `Title`, `Columns`, `Rows`, `TotalsLabel` (`Total`), `Currency`, `HasTotals`, `TypeOf(index)`, `TotalOf(index)`, `TotalValue(index)`, `TotalsLabelColumn()`. |
| `ExportColumn` | `Name`, `Type` (Text), `Total` (None). A string converts to a text column. |
| `ExportFile` | `Content`, `ContentType`, `FileName`. |
| `ColumnType` | `Text`, `Number`, `Money`, `Date`, `DateTime`, `Boolean`. |
| `ColumnTotal` | `None`, `Sum`, `Count`, `Average`. Sum and Average apply to Number and Money only. |

### Templates

| Type | Members |
| --- | --- |
| `ImportTemplate` | `Title`, `Columns`, `IncludeExample` (true), `PreparedRows` (1,000), `Instructions` (null). |

### Helpers

| Type | Members |
| --- | --- |
| `CellParser` | `TryNumber`, `TryDate` (`yyyy-MM-dd`), `TryDateTime` (`yyyy-MM-dd HH:mm[:ss]`, `T` and `Z` allowed), `TryBoolean` (Yes, No, true, false, 1, 0), `Fits(text, type)`. |
| `FormulaGuard` | `Starters` (`= + - @`, tab, carriage return), `IsFormulaLike(text)` (false for signed numbers). |

## MasonLab.DataPort.Csv

| Type | Notes |
| --- | --- |
| `CsvTableReader` | Separator detected (comma, semicolon, tab or pipe), quoted line breaks, BOM ignored, 1 MB per record. |
| `CsvTableWriter` | UTF-8 with BOM; formula-like cells written as `"'…"`. |
| `CsvTemplateWriter` | Header and example row; calculated columns left out. |

## MasonLab.DataPort.Excel

| Type | Notes |
| --- | --- |
| `XlsxTableReader` | First sheet; invariant cell text; formulas as text; formula-only rows skipped; expansion limits checked first. |
| `XlsxTableWriter` | Typed cells, currency format, frozen header, filters, widths, `SUBTOTAL` totals. |
| `XlsxCells` | `Write(cell, text, type, currency)`, `WriteText(cell, text)`, `MoneyFormat(currency)`, and the number format constants. For your own sheets. |
| `SheetNames` | `From(title, fallback = "Sheet1")`, `MaxLength` (31). |

## MasonLab.DataPort.Excel.Templates

| Type | Notes |
| --- | --- |
| `XlsxTemplateWriter` | Data sheet, hidden `Lists` sheet when needed, `Instructions` sheet. Throws `ArgumentException` for a formula naming an unknown column, `ArgumentOutOfRangeException` for negative `PreparedRows`. |

---

Previous: [Limits and safety](flows/limits-and-safety.md) · Next: [Troubleshooting and FAQ](troubleshooting.md)
