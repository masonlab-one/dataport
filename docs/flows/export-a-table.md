# Export a table

`TableExporter` writes an `ExportDocument` as CSV or Excel and names the file for the format.

## Flow

```mermaid
sequenceDiagram
    autonumber
    participant App
    participant TE as TableExporter
    participant W as Writer (CSV or Excel)

    App->>App: Build ExportDocument (title, columns, invariant text rows)
    App->>TE: Export(document, format, "invoices-2026-12")
    TE->>W: Write(document, buffer)
    W-->>TE: bytes
    TE-->>App: ExportFile(content, content type, "invoices-2026-12.xlsx")
```

## The document

```csharp
var document = new ExportDocument(
    "Invoices",
    [
        "Number",
        new ExportColumn("Issued") { Type = ColumnType.Date },
        new ExportColumn("Amount") { Type = ColumnType.Money, Total = ColumnTotal.Sum },
        new ExportColumn("Paid") { Type = ColumnType.Boolean },
    ],
    rows)
{
    Currency = "PKR",
    TotalsLabel = "Total",
};
```

- A plain string is a text column.
- Cells are invariant text: numbers as `1234.50`, dates as `2026-12-31`, times as `2026-12-31 18:30:00`, booleans as
  `Yes` or `No`. Format them with `CultureInfo.InvariantCulture`. A null cell is empty.
- One writer per format serves every list in the app, because the document carries everything a writer needs.

## CSV

- UTF-8 with a BOM, so Excel opens Urdu, Arabic and accented text correctly.
- A header line and one line per row; cells are quoted only when needed.
- Column types and totals don't apply: CSV stays plain text that a machine reads line by line.
- A cell that starts with `=`, `+`, `-`, `@`, a tab or a carriage return is written as `"'=..."`, so a spreadsheet
  shows it as text instead of running it (CSV injection, CWE-1236). A signed number such as `-12.50` stays a number.

## Excel

- One sheet named after the title, cleaned to a valid sheet name (31 characters, no `[ ] : * ? / \`).
- A bold, frozen header with filters.
- Typed cells: Number and Money as numbers (Money with the currency code in its format), Date and DateTime as dates,
  Boolean as TRUE and FALSE. A cell that does not parse as its column's type is written as text, so no value is lost.
- Column widths estimated from the header and the first 200 rows.
- Text that starts like a formula is stored as a string with Excel's quote prefix; it is never a formula.

### Totals

When a column has a `Total`, a bold totals row ends the sheet:

| Total | Excel formula | Applies to |
| --- | --- | --- |
| `Sum` | `SUBTOTAL(109, …)` | Number and Money columns |
| `Average` | `SUBTOTAL(101, …)` | Number and Money columns |
| `Count` | `SUBTOTAL(103, …)` | Any column: the cells with a value |

`SUBTOTAL` skips rows a filter hides, so the totals follow the filter. The label (`TotalsLabel`) sits in the first
column without a total. The workbook asks Excel to calculate on open, so the totals show at once. CSV writes no totals.
`ExportDocument.TotalValue(column)` gives the same totals in code, for a report or a summary line.

---

Previous: [Check rows](check-rows.md) · Next: [Import templates](import-templates.md)
