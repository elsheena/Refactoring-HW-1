using System;
using System.Text.RegularExpressions;

namespace PersonalFinanceCli.Domain.Services;

public static class CardIdMapper
{
    public static Guid ToGuid(int cardId)
    {
        var raw = cardId.ToString("D12");
        return Guid.Parse($"00000000-0000-0000-0000-{raw}");
    }

    public static int ToCardId(Guid guid)
    {
        var raw = guid.ToString("N");
        var tail = raw[20..];
        return int.TryParse(tail, out var result) ? result : -1;
    }

    public static int? ResolveCardId(string raw)
    {
        if (int.TryParse(raw, out var numericId))
        {
            return numericId;
        }

        if (Regex.IsMatch(raw, "^[0-9a-fA-F-]{36}$") && Guid.TryParse(raw, out var parsedGuid))
        {
            return ToCardId(parsedGuid);
        }

        return null;
    }
}
