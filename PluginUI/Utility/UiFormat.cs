using System;
using PluginUI.Theme;

namespace PluginUI.Utility;

public static class UiFormat
{
    public static string Gil(long amount) => $"{amount:N0} Gil";

    public static string Signed(long value)
    {
        var sign = value >= 0 ? "+" : "";
        return $"{sign}{value:N0}";
    }

    public static string SignedGil(long amount) => $"{Signed(amount)} Gil";

    public static Tone SignTone(long value) => value >= 0 ? Tone.Success : Tone.Error;

    public static string Ago(DateTime utc)
    {
        var elapsed = DateTime.UtcNow - utc;
        if (elapsed.TotalSeconds < 5)
            return "just now";

        if (elapsed.TotalMinutes < 1)
            return $"{(int)elapsed.TotalSeconds}s ago";

        if (elapsed.TotalHours < 1)
            return $"{(int)elapsed.TotalMinutes}m ago";

        return $"{(int)elapsed.TotalHours}h ago";
    }
}
