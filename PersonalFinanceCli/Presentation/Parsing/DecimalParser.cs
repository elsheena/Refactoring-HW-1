using System.Globalization;

namespace PersonalFinanceCli.Presentation.Parsing;

public static class DecimalParser
{
    public static bool TryParseFlexibleDecimal(string raw, out decimal value)
    {
        var normalized = raw.Trim().Replace(',', '.');
        return decimal.TryParse(
            normalized,
            NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out value);
    }
}
