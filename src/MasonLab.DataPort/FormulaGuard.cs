using System.Globalization;

namespace MasonLab.DataPort;

/// <summary>
/// Spots text that a spreadsheet would run as a formula (CSV and formula injection, CWE-1236), so writers store it as
/// inert text. A signed number such as <c>-12.5</c> stays a number.
/// </summary>
public static class FormulaGuard
{
    /// <summary>The characters a spreadsheet may start a formula on: <c>= + - @</c>, tab and carriage return.</summary>
    public static IReadOnlyList<char> Starters { get; } = ['=', '+', '-', '@', '\t', '\r'];

    /// <summary>Whether <paramref name="text"/> starts like a formula and is not a plain signed number.</summary>
    public static bool IsFormulaLike(string? text) =>
        text is { Length: > 0 } && Starters.Contains(text[0]) && !IsSignedNumber(text);

    private static bool IsSignedNumber(string text) =>
        text.Length > 1 && text[0] is '-' or '+'
        && decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out _);
}
