using System.IO.Compression;

namespace MasonLab.DataPort.Excel;

/// <summary>
/// Judges a workbook from its zip directory before it is opened: .NET stops each part at its declared length, so the
/// declared sizes bound what the workbook can expand to.
/// </summary>
internal static class ZipGuard
{
    public static bool ExpandsTooFar(byte[] content, ImportLimits limits)
    {
        using var archive = new ZipArchive(new MemoryStream(content, writable: false), ZipArchiveMode.Read);
        long expanded = 0;
        foreach (var entry in archive.Entries)
        {
            expanded += entry.Length;
            if (expanded > limits.MaxExpandedBytes || entry.Length > (entry.CompressedLength + 1) * limits.MaxExpansionRatio)
            {
                return true;
            }
        }

        return false;
    }
}
