<p align="center"><img src="https://raw.githubusercontent.com/masonlab-one/dataport/main/assets/logo.png" alt="MasonLab" width="96"></p>

# MasonLab DataPort

[![CI](https://github.com/masonlab-one/dataport/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/masonlab-one/dataport/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/vpre/MasonLab.DataPort?label=NuGet)](https://www.nuget.org/packages/MasonLab.DataPort)
[![.NET](https://img.shields.io/badge/.NET-10.0%20%7C%2011.0-512BD4)](https://dotnet.microsoft.com/)
[![License: MIT OR Apache-2.0](https://img.shields.io/badge/license-MIT%20OR%20Apache--2.0-blue)](https://github.com/masonlab-one/dataport#licence)
[![Docs](https://img.shields.io/badge/docs-docs.masonlab.one-2563EB)](https://docs.masonlab.one/packages/dataport/)

Let users **import** lists from CSV and Excel files, **export** them back (or print them as PDF), and **download a
template** to fill in, with
one model for every page of your app. Uploads are read safely (size, row and decompression-bomb limits, formulas never
run), every row is checked before anything is written, and exports never hand a spreadsheet a formula to run.

| Package | What it adds | Depends on |
| --- | --- | --- |
| **MasonLab.DataPort** | The model: export documents, import tables, row errors, checks, limits, templates, and the reader and writer contracts | Nothing |
| **MasonLab.DataPort.Csv** | Read CSV uploads, write CSV exports and CSV templates | CsvHelper |
| **MasonLab.DataPort.Excel** | Read `.xlsx` uploads, write typed `.xlsx` exports with totals | ClosedXML |
| **MasonLab.DataPort.Excel.Templates** | Write `.xlsx` import templates with dropdowns, checks, formulas and an Instructions sheet | MasonLab.DataPort.Excel |
| **MasonLab.DataPort.Pdf** | Print exports as A4 PDF reports with formatted cells, totals and page numbers | OnePdf (MIT OR Apache-2.0) |

## What you get

- **One reader for every import.** `TableImporter` picks the CSV or Excel reader from the file name and returns a
  header plus text rows that keep the row numbers the user sees, so an error says "row 14", not "record 12".
- **Safe uploads.** A size limit and a row limit (10,000 rows and 5 MB by default), and an Excel file whose parts would
  expand past 50 MB, or more than 100 times their compressed size, is refused before it is opened. Formulas are read
  as their text, never evaluated. Every failure is a result, never an exception.
- **Checks before writes.** `ImportCheck` finds missing required columns, empty required cells, numbers, dates and
  yes/no values that don't parse, and values outside a column's allowed list, then runs your own row validator on the
  rows that passed. It keeps the first 200 errors and counts all of them.
- **Exports that are safe to open.** CSV is UTF-8 with a BOM, so Excel shows Urdu, Arabic and accented text correctly;
  a cell starting with `=`, `+`, `-` or `@` is escaped (CSV injection, CWE-1236) while `-12.50` stays a number. Excel
  exports have typed number, amount, date and yes/no cells, a frozen header with filters, sensible column widths and a
  live `SUBTOTAL` totals row that follows the filter.
- **Printable reports.** The PDF writer prints the same document as an A4 report: a heading, typed cells in the
  reader's culture, a totals row, a header row on every page and page numbers. Wide tables turn to landscape, and
  Urdu, Arabic and CJK text fall back to the host's fonts. Long exports stop at 2,000 rows with a note pointing to
  CSV or Excel.
- **Templates people can fill in.** The Excel template highlights required columns, shows each column's note,
  offers dropdowns for allowed values, checks numbers and dates as they are typed, keeps leading zeros in text
  columns, fills calculated columns with formulas, adds an example row and lists every column on an Instructions sheet.
  The CSV template is the header and the example row.

## Install

```sh
dotnet add package MasonLab.DataPort.Csv
dotnet add package MasonLab.DataPort.Excel
dotnet add package MasonLab.DataPort.Excel.Templates   # if you offer Excel templates
dotnet add package MasonLab.DataPort.Pdf               # if you print reports
```

The format packages bring in `MasonLab.DataPort`. They target .NET 10 and .NET 11.

## Quick start

Describe the columns once:

```csharp
using MasonLab.DataPort;

ImportColumn[] columns =
[
    new("Email") { Required = true, Example = "ali@example.com" },
    new("Role") { Required = true, Choices = ["Admin", "Member"], Example = "Member" },
    new("Joined") { Type = ColumnType.Date, Example = "2026-12-31", Note = "Leave empty for today." },
];
```

Import an upload:

```csharp
using MasonLab.DataPort.Csv;
using MasonLab.DataPort.Excel;

var importer = new TableImporter([new CsvTableReader(), new XlsxTableReader()]);

var read = await importer.ReadAsync(upload.OpenReadStream(), upload.FileName);
if (!read.Succeeded)
{
    return BadRequest($"The file could not be read: {read.Error}.");
}

// UserRowValidator is your own IImportRowValidator: lookups, duplicates, business rules.
var check = ImportCheck.Run(read.Table, columns, new UserRowValidator(existingEmails));
if (!check.Passed)
{
    return BadRequest(check.Errors);   // each error has its row number, column, code and message
}

foreach (var row in check.ValidRows)
{
    var email = read.Table.Cell(row, "Email");
    // ...
}
```

Export a list:

```csharp
var exporter = new TableExporter([new CsvTableWriter(), new XlsxTableWriter()]);

var document = new ExportDocument(
    "Invoices",
    ["Number", new ExportColumn("Amount") { Type = ColumnType.Money, Total = ColumnTotal.Sum }],
    [.. invoices.Select(invoice => new[] { invoice.Number, invoice.Amount.ToString(CultureInfo.InvariantCulture) })])
{
    Currency = "PKR",
};

var file = exporter.Export(document, DataFormat.Xlsx, "invoices-2026-12");
return File(file.Content, file.ContentType, file.FileName);
```

Print the same document as a PDF report:

```csharp
using MasonLab.DataPort.Pdf;

var printer = new PdfTableWriter(new PdfReportOptions { Publisher = "Acme Traders" });
var exporter = new TableExporter([new CsvTableWriter(), new XlsxTableWriter(), printer]);
var pdf = exporter.Export(document, DataFormat.Pdf, "invoices-2026-12");   // invoices-2026-12.pdf
```

Offer a template:

```csharp
using MasonLab.DataPort.Excel.Templates;

var templates = new TemplateExporter([new CsvTemplateWriter(), new XlsxTemplateWriter()]);
var file = templates.Export(new ImportTemplate("Users", columns), DataFormat.Xlsx, "users-import-template");
```

The [documentation](https://docs.masonlab.one/packages/dataport/) walks through each flow, with diagrams, the full
reference and fixes for common problems.

## How it compares

| | Import with row numbers and checks | Upload limits and zip-bomb guard | Injection-safe export | Fill-in templates |
| --- | --- | --- | --- | --- |
| **MasonLab.DataPort** | Yes | Yes | CSV and Excel | CSV and Excel (dropdowns, checks, formulas) |
| [CsvHelper](https://www.nuget.org/packages/CsvHelper) alone | You write it | You write it | CSV (opt-in) | No |
| [ClosedXML](https://www.nuget.org/packages/ClosedXML) alone | You write it | You write it | You write it | You write it |
| [MiniExcel](https://www.nuget.org/packages/MiniExcel) | Mapping to classes | You write it | You write it | Fill a template you design |

(As of December 2026.) DataPort is built on CsvHelper and ClosedXML; it adds the parts every app writes again.

## Documentation

Full docs: [docs.masonlab.one/packages/dataport](https://docs.masonlab.one/packages/dataport/). The same pages are in
[`docs/`](https://github.com/masonlab-one/dataport/tree/main/docs): start with
[Getting started](https://github.com/masonlab-one/dataport/blob/main/docs/getting-started.md).

## Contributing

See [CONTRIBUTING.md](https://github.com/masonlab-one/dataport/blob/main/CONTRIBUTING.md). Security issues:
[SECURITY.md](https://github.com/masonlab-one/dataport/blob/main/SECURITY.md).

## Licence

Licensed under either of [MIT](https://github.com/masonlab-one/dataport/blob/main/LICENSE-MIT) or
[Apache-2.0](https://github.com/masonlab-one/dataport/blob/main/LICENSE-APACHE), at your option. The packages depend
on [CsvHelper](https://github.com/JoshClose/CsvHelper) (MS-PL or Apache-2.0) and
[ClosedXML](https://github.com/ClosedXML/ClosedXML) (MIT).
