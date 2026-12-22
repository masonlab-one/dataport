using System.Globalization;
using System.Text.RegularExpressions;
using ClosedXML.Excel;

namespace MasonLab.DataPort.Excel.Templates;

/// <summary>
/// Turns a column's <see cref="ImportColumn.Formula"/> into each row's formula: every <c>{Name}</c> becomes that
/// column's cell in the same row, so <c>={Quantity}*{Unit price}</c> on row 5 is <c>B5*C5</c>. A formula that names
/// columns shows nothing until one of them is filled: <c>IF(COUNTA(B5,C5)=0,"",B5*C5)</c>.
/// </summary>
internal static partial class TemplateFormulas
{
    public static IReadOnlyList<Func<int, string>> Compile(IReadOnlyList<ImportColumn> columns)
    {
        var letters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        for (var index = 0; index < columns.Count; index++)
        {
            letters.TryAdd(columns[index].Name.Trim(), XLHelper.GetColumnLetterFromNumber(index + 1));
        }

        return [.. columns.Select(column => column.IsComputed ? Compile(column, letters) : _ => string.Empty)];
    }

    private static Func<int, string> Compile(ImportColumn column, Dictionary<string, string> letters)
    {
        var formula = column.Formula!.Trim().TrimStart('=');
        var unknown = Reference().Matches(formula).Select(reference => reference.Groups[1].Value).FirstOrDefault(name => !letters.ContainsKey(name.Trim()));
        if (unknown is not null)
        {
            throw new ArgumentException($"The formula of '{column.Name}' names '{unknown}', which is not a column of the template.", nameof(column));
        }

        var named = Reference().Matches(formula).Select(reference => letters[reference.Groups[1].Value.Trim()]).Distinct(StringComparer.Ordinal).ToList();
        return row =>
        {
            var number = row.ToString(CultureInfo.InvariantCulture);
            var cells = Reference().Replace(formula, reference => letters[reference.Groups[1].Value.Trim()] + number);
            return named.Count == 0 ? cells : $"IF(COUNTA({string.Join(",", named.Select(letter => letter + number))})=0,\"\",{cells})";
        };
    }

    [GeneratedRegex(@"\{([^{}]+)\}", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Reference();
}
