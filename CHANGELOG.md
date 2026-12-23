# Changelog

All notable changes to the MasonLab.DataPort packages are documented here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and the packages follow
[Semantic Versioning](https://semver.org/spec/v2.0.0.html). All five packages share one version.

## [Unreleased]

## [0.2.0] - 2026-12-23

### Added

- `MasonLab.DataPort.Pdf`: `PdfTableWriter` prints an `ExportDocument` as an A4 report: a heading, typed cells in the
  culture (amounts with the currency, dates in the short format), a totals row, a header row on every page, page
  numbers, landscape for wide tables, and a 2,000-row cap with a note (`MaxRows`). `PdfReportOptions`,
  `PdfReportHeading`, `PdfReportText` and `PdfReportColors` set the heading, culture, fonts, words and colors
  (title, text, rules, header and totals fills, striped rows). Built on OnePdf
  (MIT OR Apache-2.0).
- `DataFormat.Pdf` and `DataFormats.PdfContentType`; `FromFileName` recognises `.pdf`. No reader reads one, so a PDF
  upload is `UnsupportedFormat`.

## [0.1.0] - 2026-12-22

### Added

- `MasonLab.DataPort`: `ExportDocument` with typed columns and totals, `ImportTable` and `ImportRow` with the file's own
  row numbers, `ImportReadResult` and `ImportReadError`, `ImportLimits` (10,000 rows, 5 MB, 50 MB expanded, ratio 100),
  `ImportCheck` (required columns and cells, types, choices, then your `IImportRowValidator`), `ImportColumn` and
  `ImportTemplate`, `CellParser`, `FormulaGuard`, and the `TableImporter`, `TableExporter` and `TemplateExporter`
  entry points over the `ITableReader`, `ITableWriter` and `ITemplateWriter` contracts.
- `MasonLab.DataPort.Csv`: `CsvTableReader` (separator detected, blank lines skipped with their numbers kept, 1 MB
  record limit), `CsvTableWriter` (UTF-8 with BOM, formula-like cells escaped, negative numbers kept) and
  `CsvTemplateWriter`.
- `MasonLab.DataPort.Excel`: `XlsxTableReader` (decompression-bomb guard, formulas kept as text, invariant cell text,
  formula-only rows skipped) and `XlsxTableWriter` (typed cells, currency formats, frozen header, filters, widths,
  `SUBTOTAL` totals), plus `XlsxCells` and `SheetNames`.
- `MasonLab.DataPort.Excel.Templates`: `XlsxTemplateWriter` with highlighted required headers, notes, dropdowns (long
  lists on a hidden sheet), number and date checks, text columns that keep leading zeros, formula columns, an example
  row and an Instructions sheet.

[Unreleased]: https://github.com/masonlab-one/dataport/compare/v0.2.0...HEAD
[0.2.0]: https://github.com/masonlab-one/dataport/compare/v0.1.0...v0.2.0
[0.1.0]: https://github.com/masonlab-one/dataport/releases/tag/v0.1.0
