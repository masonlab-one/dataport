# Export a table

`TableExporter` writes an `ExportDocument` as CSV, Excel or PDF and names the file for the format.

## Flow

```mermaid
sequenceDiagram
    autonumber
    participant App
    participant TE as TableExporter
    participant W as Writer (CSV, Excel or PDF)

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

## PDF

`PdfTableWriter` (package `MasonLab.DataPort.Pdf`) prints the document as an A4 report:

- **Heading.** A first line (the publisher, such as your app or the reader's organization), the title, and a note
  under it: by default `Generated` and the UTC date and time.
- **Typed cells in the reader's culture.** Number and Money columns align right; Money shows the currency code; Date
  and DateTime print in the culture's short formats. A cell that does not parse as its type prints as it is.
- **Totals.** The same totals as Excel, computed over the printed rows, in a bold last row.
- **Pages.** The header row repeats on every page, the footer numbers them (`Page 2 of 5`), and a table of more than
  six columns, or more text across than a portrait line holds, turns to landscape.
- **A row cap.** At most 2,000 rows (`MaxRows`), then a note: "The first 2,000 of 9,412 rows, and their totals. Export
  CSV or Excel for all of them." A PDF is laid out on the request, so the cap keeps it quick.
- **Fonts.** Bundled fonts first, then the host's for scripts they lack: Urdu, Arabic, CJK and emoji print when the
  host has a font for them (on Linux, install `fonts-noto-core` or point `ONEPDF_FONT_DIRS` at a folder). A missing
  glyph never fails the write; the writer logs one warning for the report.
- **Colors.** Black text, a blue title and grey rules by default. `Colors` changes any of them to your brand: the title,
  text, notes, rules, the header row's text and fill, striped rows, and the totals row's text, fill and rule.

```csharp
using MasonLab.DataPort.Pdf;
using OnePdf.Layout; // LayoutColor

var writer = new PdfTableWriter(
    new PdfReportOptions
    {
        Publisher = "Acme Traders",               // the heading's first line
        Culture = CultureInfo.GetCultureInfo("ur-PK"),
        MaxRows = 2_000,                          // null prints every row
        Text = PdfReportText.English,             // or your translated words
        Colors = PdfReportColors.Default with     // change only what your brand needs
        {
            Title = LayoutColor.FromHex("#0F766E"),
            HeaderText = LayoutColor.White,
            HeaderBackground = LayoutColor.FromHex("#0F766E"),
            StripeBackground = LayoutColor.FromHex("#F1F5F9"),
        },
    },
    logger);                                      // optional ILogger<PdfTableWriter>

// Through TableExporter, with the default heading:
var file = new TableExporter([writer]).Export(document, DataFormat.Pdf, "invoices-2026-12");

// Or with a heading for this reader, such as their organization and time zone:
var bytes = writer.Render(document, new PdfReportHeading("Karachi branch", "Generated 23/12/2026 14:05 PKT"));
```

```mermaid
flowchart TD
    D["ExportDocument"] --> C{"More rows than MaxRows?"}
    C -->|yes| T["Keep the first MaxRows<br/>and add the note"]
    C -->|no| F
    T --> F["Format each cell by its column type<br/>in the culture; totals of the printed rows"]
    F --> O{"More than 6 columns,<br/>or wider than a portrait line?"}
    O -->|yes| L["A4 landscape"]
    O -->|no| P["A4 portrait"]
    L --> R["Heading, table with repeating header,<br/>totals row, page numbers"]
    P --> R
    R --> B(["PDF bytes"])
```

A PDF is written only: an upload named `.pdf` reads as `UnsupportedFormat`.

---

Previous: [Check rows](check-rows.md) · Next: [Import templates](import-templates.md)
