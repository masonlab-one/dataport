# Security policy

## Supported versions

Only the latest released version on nuget.org gets security fixes. Before 1.0.0, that is the latest 0.x release.

## Reporting a vulnerability

Please **don't** open a public issue. Report it privately through GitHub's
[private vulnerability reporting](https://github.com/masonlab-one/dataport/security/advisories/new).

Include what you found, how to reproduce it, and which version it affects. We aim to reply within 5 working days and to
agree a disclosure date with you.

## Scope

In scope: the `MasonLab.DataPort` packages in this repository (the core, Csv, Excel and Excel.Templates).

## What the packages defend against

Uploaded files are untrusted. The readers refuse files over `ImportLimits.MaxBytes` and with more than
`ImportLimits.MaxRows` data rows, and the Excel reader refuses a workbook whose parts would expand past
`ImportLimits.MaxExpandedBytes` or `ImportLimits.MaxExpansionRatio` before it is opened. Formulas in uploads are read
as text and never evaluated. Exports escape cells that a spreadsheet would run as formulas (CWE-1236).

A file that gets past these limits, makes a reader hang or use far more memory than its size suggests, or an export
cell that a spreadsheet runs as a formula, is a vulnerability: report it as above.
