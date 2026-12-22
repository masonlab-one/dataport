namespace MasonLab.DataPort.Excel;

/// <summary>Turns a title into a name Excel accepts for a sheet.</summary>
public static class SheetNames
{
    /// <summary>The longest sheet name Excel accepts.</summary>
    public const int MaxLength = 31;

    private static readonly char[] Forbidden = ['[', ']', ':', '*', '?', '/', '\\'];

    /// <summary>
    /// <paramref name="title"/> without the characters a sheet name may not hold, trimmed (apostrophes too, which may not
    /// start or end one) and cut to 31 characters; <paramref name="fallback"/> when nothing is left.
    /// </summary>
    public static string From(string? title, string fallback = "Sheet1")
    {
        var name = new string([.. (title ?? string.Empty).Where(c => Array.IndexOf(Forbidden, c) < 0 && !char.IsControl(c))]).Trim().Trim('\'').Trim();
        if (name.Length == 0)
        {
            return fallback;
        }

        return name.Length > MaxLength ? name[..MaxLength].TrimEnd() : name;
    }
}
