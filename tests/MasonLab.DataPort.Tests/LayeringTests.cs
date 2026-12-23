using System.Reflection;
using MasonLab.DataPort.Csv;
using MasonLab.DataPort.Excel;
using MasonLab.DataPort.Excel.Templates;
using MasonLab.DataPort.Pdf;

namespace MasonLab.DataPort.Tests;

// The core stays free of dependencies, and each format package depends only on the core, its own library and, for the
// templates, the Excel package.
public sealed class LayeringTests
{
    [Fact]
    public void The_core_references_only_the_runtime() =>
        Assert.All(References(typeof(ImportTable).Assembly), name => Assert.True(IsRuntime(name), name));

    [Fact]
    public void The_csv_package_references_the_core_and_CsvHelper() =>
        Assert.Equal(["CsvHelper", "MasonLab.DataPort"], References(typeof(CsvTableReader).Assembly).Where(name => !IsRuntime(name)).Order());

    [Fact]
    public void The_excel_packages_reference_the_core_and_ClosedXML() =>
        Assert.All(
            References(typeof(XlsxTableReader).Assembly).Concat(References(typeof(XlsxTemplateWriter).Assembly)).Where(name => !IsRuntime(name)),
            name => Assert.Contains(name, new[] { "ClosedXML", "DocumentFormat.OpenXml", "DocumentFormat.OpenXml.Framework", "MasonLab.DataPort", "MasonLab.DataPort.Excel" }));

    [Fact]
    public void The_pdf_package_references_the_core_and_OnePdf() =>
        Assert.All(
            References(typeof(PdfTableWriter).Assembly).Where(name => !IsRuntime(name)),
            name => Assert.Contains(name, new[] { "MasonLab.DataPort", "OnePdf", "OnePdf.Layout", "OneFont" }));

    [Fact]
    public void A_zip_that_is_not_a_workbook_is_unreadable()
    {
        using var buffer = new MemoryStream();
        using (var archive = new System.IO.Compression.ZipArchive(buffer, System.IO.Compression.ZipArchiveMode.Create, leaveOpen: true))
        {
            using var entry = archive.CreateEntry("readme.txt").Open();
            entry.Write("hello"u8);
        }

        Assert.Equal(ImportReadError.Unreadable, new XlsxTableReader().Read(buffer.ToArray(), ImportLimits.Default).Error);
    }

    private static IEnumerable<string> References(Assembly assembly) => assembly.GetReferencedAssemblies().Select(name => name.Name!);

    private static bool IsRuntime(string name) => name is "netstandard" or "mscorlib" || name.StartsWith("System", StringComparison.Ordinal) || name.StartsWith("Microsoft.", StringComparison.Ordinal);
}
