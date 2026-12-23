# Troubleshooting and FAQ

## A valid-looking CSV file reads as Unreadable or with odd characters

Save it as UTF-8 ("CSV UTF-8" in Excel). Files saved in a legacy code page read with replacement characters. A file
that is really an Excel workbook renamed to `.csv` is `Unreadable`.

## An Excel upload is refused as ExpandsTooFar

The workbook's parts would expand past 50 MB, or one part more than 100 times its compressed size. Real workbooks
within the row limit stay well under both. If you raise `MaxRows`, raise `MaxExpandedBytes` with it; keep the ratio.

## An old .xls file is UnsupportedFormat

Only `.xlsx` is read. Ask users to save as Excel Workbook (`.xlsx`).

## Dates fail with NotADate

From CSV, dates must be `yyyy-MM-dd`, because `31/12/2026` means different days in different countries. In Excel,
real date cells pass whatever their display format; a date typed as text (left-aligned in Excel) is text and must be
`yyyy-MM-dd` too. The Excel template's date check makes users type real dates.

## Numbers with commas fail

`1,234.50` passes; `1.234,50` (comma as the decimal mark) fails, since cells are read as invariant text. In Excel,
numbers are stored without a format, so this only happens with CSV or numbers typed as text.

## Leading zeros disappear

In the Excel template, text columns are formatted as text, so `00123` stays `00123`. In a workbook the user made
themselves, Excel may have turned it into the number 123 before upload; nothing can bring the zeros back. Offer the
template.

## The example row was imported

It is data like any other row. Set `IncludeExample = false`, or say in `Instructions` to replace it.

## A calculated column arrives as formula text

Calculated columns help the person filling in the file; the reader never evaluates formulas, and `ImportCheck` skips
those columns. Compute the value again on the server.

## Exported text starts with an apostrophe in CSV

That is the CSV injection escape: the cell started with `=`, `+`, `-` or `@` and was not a number. Spreadsheets show the
apostrophe-prefixed text as typed. See [Limits and safety](flows/limits-and-safety.md).

## Why are cells text instead of typed values?

One model fits every format and every page: a writer formats text by the column's type, and `CellParser` parses it the
same way the checks do. Format values with `CultureInfo.InvariantCulture` when you build an `ExportDocument`.

## Can I read a sheet other than the first?

Not in this version: put the data on the first sheet, as the templates do.

## Urdu or Arabic shows as empty boxes in the PDF

The bundled fonts cover Latin text; other scripts use the host's fonts. Install a font for the script (on Debian or
Ubuntu, `fonts-noto-core`; for Nastaliq, `fonts-noto-extra`) or set `ONEPDF_FONT_DIRS` to a folder of `.ttf` files.
The writer logs a warning naming the first missing glyph.

## The PDF stops at 2,000 rows

That is `PdfReportOptions.MaxRows`, so a request stays quick; the report says how many rows it left out. Raise it, set
it to null, or offer CSV or Excel for the full list.

## Can I add another format?

You can replace any reader or writer with your own by implementing `ITableReader`, `ITableWriter` or
`ITemplateWriter` for `Csv`, `Xlsx` or (writers only) `Pdf`. The entry points route by the `DataFormat` enum, so a
new format needs a new value in a later release: open an issue.

---

Previous: [Reference](reference.md)
