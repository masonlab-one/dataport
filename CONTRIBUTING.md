# Contributing

Thanks for helping. A few rules keep the packages small and dependable:

1. **The core stays dependency-free.** `MasonLab.DataPort` holds the model, the checks and the contracts; anything
   that needs a library goes in a format package. A test checks the references.
2. **Uploads are hostile.** A reader never throws for a bad file, never evaluates a formula, and keeps every limit in
   `ImportLimits`. A change to a reader needs a test with a broken or oversized file.
3. **Exports are safe to open.** A writer never emits a cell a spreadsheet would run as a formula; signed numbers stay
   numbers. Tests pin the exact bytes or cells.
4. **One model.** Cells are invariant text in both directions, parsed and formatted by `CellParser` rules, so the
   checks, readers and writers agree.
5. **Tests first.** Every behaviour change comes with a test in `tests/`, run on every target framework. Error codes
   and messages are part of the behaviour.
6. **Docs and changelog in the same pull request.** Update the pages in `docs/` that describe the change, and add a
   line under `[Unreleased]` in `CHANGELOG.md`.
7. **Link the issue.** Write `For #16` on its own line in the pull request, not `Fixes #16`: an issue closes when the
   release with its fix is published, not at merge.

No contributor licence agreement is needed: contributions are accepted under the project's MIT OR Apache-2.0 licence.

## Reporting security issues

See [SECURITY.md](https://github.com/masonlab-one/dataport/blob/main/SECURITY.md). Please don't open a public issue.

## Build and test

You need the .NET 11 SDK (it builds the .NET 10 target too) and the .NET 10 runtime.

```sh
dotnet test
dotnet format --verify-no-changes
dotnet pack -c Release -o artifacts
```

The build treats warnings as errors and tracks the public API in each project's `PublicAPI.*.txt` files: a new public
member goes in `PublicAPI.Unshipped.txt`. Every file in `src/` holds one type, named like the file (a test checks it).

## Releasing (maintainers)

See [RELEASING.md](https://github.com/masonlab-one/dataport/blob/main/RELEASING.md).
