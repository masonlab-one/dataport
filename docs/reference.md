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
| `DataFormat` | `Csv` (0), `Xlsx` (1), `Pdf` (2, written only). |
| `DataFormats` | `CsvContentType` (`text/csv`), `XlsxContentType`, `PdfContentType` (`application/pdf`), `Extension(format)`, `ContentType(format)`, `FromFileName(fileName)` (null for other extensions). |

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

## MasonLab.DataPort.Pdf

| Type | Notes |
| --- | --- |
| `PdfTableWriter` | `ITableWriter` for `Pdf`. `new PdfTableWriter(options = null, logger = null)`; `Write(document, stream)` with the default heading, `Write(document, heading, stream)`, `Render(document, heading)` returns the bytes. Thread-safe. Logs one warning (event id 1) per report with layout notes, such as a missing glyph. |
| `PdfReportOptions` | `MaxRows` (2,000; null for all), `Culture` (null: current culture), `Text`, `Publisher`, `Clock` (`TimeProvider.System`; null prints no default note), `Fonts` (null: bundled, then host fonts), `Colors` (`PdfReportColors.Default`). |
| `PdfReportHeading` | `Publisher` (first line), `Note` (under the title); either may be null. |
| `PdfReportColors` | `Text` (black), `Title` (#1976D2), `Note` (#616161), `Muted` (#757575, the no-rows line), `Rule` (#BDBDBD, under the heading and the column headers), `HeaderText` and `TotalsText` (null: `Text`), `HeaderBackground`, `StripeBackground` (every second row) and `TotalsBackground` (null: no fill), `RowRule` (#EEEEEE) and `TotalsRule` (#757575; null: no line). Colors are OnePdf `LayoutColor`s, such as `LayoutColor.FromHex("#0F766E")`. `Default` holds the defaults; change it with `with`. |
| `PdfReportText` | `PageNumber` (`Page {page} of {total}`), `NoRows`, `Truncated` (`{0}` printed, `{1}` exported), `Generated` (`{0}` date and time). `English` is the default. |

---

Previous: [Limits and safety](flows/limits-and-safety.md) · Next: [Troubleshooting and FAQ](troubleshooting.md)
