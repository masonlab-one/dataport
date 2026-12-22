namespace MasonLab.DataPort.Excel.Templates;

/// <summary>The words a template shows around its columns.</summary>
internal static class TemplateText
{
    public const string ComputedNote = "Calculated for you; not imported.";

    public static string HeaderNote(ImportColumn column)
    {
        if (column.IsComputed)
        {
            return Join(ComputedNote, column.Note);
        }

        return Join(column.Required ? "Required." : null, column.Note);
    }

    public static string Requirement(ImportColumn column)
    {
        if (column.IsComputed)
        {
            return "Calculated";
        }

        return column.Required ? "Yes" : "No";
    }

    public static string TypeName(ColumnType type) => type switch
    {
        ColumnType.Number => "Number",
        ColumnType.Money => "Amount",
        ColumnType.Date => "Date",
        ColumnType.DateTime => "Date and time",
        ColumnType.Boolean => "Yes or No",
        _ => "Text",
    };

    public static string Join(string? first, string? second) =>
        string.Join(" ", new[] { first, second }.Where(part => !string.IsNullOrWhiteSpace(part)));

    public static string Cut(string text, int length) => text.Length <= length ? text : text[..length];
}
