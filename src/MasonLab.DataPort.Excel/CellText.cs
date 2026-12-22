using System.Globalization;
using ClosedXML.Excel;

namespace MasonLab.DataPort.Excel;

/// <summary>A cell as the invariant text an import reads, whatever its number format shows.</summary>
internal static class CellText
{
    public static string Of(IXLCell cell)
    {
        if (cell.HasFormula)
        {
            return "=" + cell.FormulaA1;
        }

        var value = cell.Value;
        return value.Type switch
        {
            XLDataType.Text => value.GetText(),
            XLDataType.Number => ((decimal)value.GetNumber()).ToString(CultureInfo.InvariantCulture),
            XLDataType.Boolean => value.GetBoolean() ? "true" : "false",
            XLDataType.DateTime => Moment(value.GetDateTime()),
            XLDataType.TimeSpan => value.GetTimeSpan().ToString("c", CultureInfo.InvariantCulture),
            XLDataType.Error => cell.GetFormattedString(),
            _ => string.Empty,
        };
    }

    private static string Moment(DateTime time) =>
        time.TimeOfDay == TimeSpan.Zero
            ? time.ToString("yyyy'-'MM'-'dd", CultureInfo.InvariantCulture)
            : time.ToString("yyyy'-'MM'-'dd HH':'mm':'ss", CultureInfo.InvariantCulture);
}
