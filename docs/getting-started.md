# Getting started

This page takes you from install to a page that imports, exports and offers a template. Each step links to the flow
page with the details.

## 1. Install

```sh
dotnet add package MasonLab.DataPort.Csv
dotnet add package MasonLab.DataPort.Excel
dotnet add package MasonLab.DataPort.Excel.Templates
```

Leave out the packages for formats you don't offer. All of them target .NET 10 and .NET 11.

## 2. Create the entry points once

The three entry points take the readers and writers you want. They hold no state, so one instance each serves the
whole app; with dependency injection, register them as singletons.

```csharp
using MasonLab.DataPort;
using MasonLab.DataPort.Csv;
using MasonLab.DataPort.Excel;
using MasonLab.DataPort.Excel.Templates;
using MasonLab.DataPort.Pdf;

services.AddSingleton(new TableImporter([new CsvTableReader(), new XlsxTableReader()]));
services.AddSingleton(new TableExporter([new CsvTableWriter(), new XlsxTableWriter(), new PdfTableWriter()]));
services.AddSingleton(new TemplateExporter([new CsvTemplateWriter(), new XlsxTemplateWriter()]));
```

## 3. Describe the columns a page imports

```csharp
static readonly ImportColumn[] UserColumns =
[
    new("Email") { Required = true, Example = "ali@example.com" },
    new("Name") { Required = true, Example = "Ali Raza" },
    new("Role") { Required = true, Choices = ["Admin", "Member"], Example = "Member" },
    new("Joined") { Type = ColumnType.Date, Example = "2026-12-31", Note = "Leave empty for today." },
];
```

The same list drives the [checks](flows/check-rows.md) and the [templates](flows/import-templates.md), so they never
disagree.

## 4. Read the upload

```csharp
var read = await importer.ReadAsync(upload.OpenReadStream(), upload.FileName, cancellationToken: cancellationToken);
if (!read.Succeeded)
{
    return BadRequest(read.Error.ToString());   // Empty, TooManyRows, TooLarge, ExpandsTooFar, Unreadable, UnsupportedFormat
}
```

Details: [Read an upload](flows/read-an-upload.md).

## 5. Check every row before you write

```csharp
var check = ImportCheck.Run(read.Table, UserColumns, new UserRowValidator(existingEmails));
if (!check.Passed)
{
    return BadRequest(check.Errors);
}

foreach (var row in check.ValidRows)
{
    var email = read.Table.Cell(row, "Email");
    var role = read.Table.Cell(row, "Role");
}
```

Write all rows in one transaction, or none. Details: [Check rows](flows/check-rows.md).

## 6. Export the same list

```csharp
var document = new ExportDocument("Users", ["Email", "Name", "Role", new ExportColumn("Joined") { Type = ColumnType.Date }], rows);
var file = exporter.Export(document, DataFormat.Xlsx, "users");
return Results.File(file.Content, file.ContentType, file.FileName);
```

`DataFormat.Pdf` prints the same document as a report. Details: [Export a table](flows/export-a-table.md).

## 7. Offer a template

```csharp
var file = templates.Export(new ImportTemplate("Users", UserColumns), DataFormat.Xlsx, "users-import-template");
```

Details: [Import templates](flows/import-templates.md). Before you go live, read
[Limits and safety](flows/limits-and-safety.md).

---

Next: [Read an upload](flows/read-an-upload.md)
