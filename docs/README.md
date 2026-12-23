# MasonLab DataPort documentation

How the DataPort packages import and export tables as CSV and Excel files, print them as PDF reports, and write the
templates users fill in. The
project [README](https://github.com/masonlab-one/dataport#readme) has the short pitch and a quick example.

## Reading order

New to DataPort? Read [Getting started](getting-started.md) first. It walks the whole journey and links each step to
its flow page; every page ends with links to the previous and next page in this order.

| Step | Page | What it covers |
| --- | --- | --- |
| 1 | [Getting started](getting-started.md) | Start here: install, describe columns, import, export and offer a template. |
| 2 | [Read an upload](flows/read-an-upload.md) | Picking the reader, row numbers, cell text, limits and every read error. |
| 3 | [Check rows](flows/check-rows.md) | Required columns and cells, types, choices, your own validator, error limits. |
| 4 | [Export a table](flows/export-a-table.md) | Documents, column types, totals, CSV, Excel and PDF output, injection escaping. |
| 5 | [Import templates](flows/import-templates.md) | The CSV and Excel templates: notes, dropdowns, checks, formulas, the example row. |
| 6 | [Limits and safety](flows/limits-and-safety.md) | Size, row and decompression limits, formulas in uploads and exports. |
| 7 | [Reference](reference.md) | Every type, member, default and error code. |
| 8 | [Troubleshooting and FAQ](troubleshooting.md) | Fixes for the problems people hit first, and answers to common questions. |

## The packages

```mermaid
flowchart LR
    core["MasonLab.DataPort<br/>model, checks, contracts"]
    csv["MasonLab.DataPort.Csv<br/>CsvHelper"]
    xlsx["MasonLab.DataPort.Excel<br/>ClosedXML"]
    tpl["MasonLab.DataPort.Excel.Templates"]
    pdf["MasonLab.DataPort.Pdf<br/>OnePdf"]
    csv --> core
    xlsx --> core
    tpl --> xlsx
    pdf --> core
```

The core has no dependencies. Your import and export code talks to the core's types; the format packages only supply
readers and writers.
