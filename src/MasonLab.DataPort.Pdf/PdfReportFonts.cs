using OnePdf;
using OnePdf.Layout;

namespace MasonLab.DataPort.Pdf;

/// <summary>The default fonts: the bundled faces, then the host's fonts for scripts they lack.</summary>
internal static class PdfReportFonts
{
    // Families tried in order for a character the text's own font lacks; ones the host does not have are skipped.
    private static readonly string[] Fallbacks =
    [
        "Noto Naskh Arabic", "Noto Sans Arabic", "Noto Nastaliq Urdu", "Segoe UI", "Arial", "Tahoma",
        "Noto Color Emoji", "Segoe UI Emoji", "Apple Color Emoji",
        "Noto Sans CJK SC", "Microsoft YaHei", "PingFang SC",
        "Segoe UI Symbol", "DejaVu Sans",
    ];

    private static readonly Lazy<TextFontRegistry> Shared = new(Create);

    /// <summary>Built once and shared, as adding fonts to a registry is not thread-safe.</summary>
    public static TextFontRegistry Registry => Shared.Value;

    private static TextFontRegistry Create()
    {
        var registry = TextFontRegistry.CreateDefault();
        registry.UseSystemFonts(PdfFontProviders.Default);
        foreach (var family in Fallbacks)
        {
            registry.FallbackFamilies.Add(family);
        }

        return registry;
    }
}
