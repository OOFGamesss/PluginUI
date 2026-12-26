using System;
using System.Collections.Generic;
using System.Numerics;

namespace PluginUI.Theme;

public static class Palette
{
    private static readonly PaletteColour[] Names = Enum.GetValues<PaletteColour>();
    private static readonly Vector4[] Official = CreateOfficial();
    private static readonly Vector4[] Current = CreateOfficial();

    public static void Reset() => Official.CopyTo(Current, 0);

    public static void Import(IReadOnlyDictionary<string, string>? changes)
    {
        Reset();

        if (changes == null)
            return;

        foreach (var name in Names)
        {
            if (!changes.TryGetValue(name.ToString(), out var text))
                continue;

            if (HexColour.TryParse(text, out var colour))
                Set(name, colour);
        }
    }

    public static Dictionary<string, string> ExportChanges()
    {
        var changes = new Dictionary<string, string>();

        foreach (var name in Names)
        {
            var currentText = HexColour.Format(Get(name));
            var officialText = OfficialText(name);
            if (currentText != officialText)
                changes[name.ToString()] = currentText;
        }

        return changes;
    }

    internal static Vector4 Get(PaletteColour name) => Current[(int)name];

    internal static void Set(PaletteColour name, Vector4 colour) => Current[(int)name] = colour;

    internal static Vector4 Lane(int laneNumber)
    {
        var laneCount = PaletteColour.Lane10 - PaletteColour.Lane1 + 1;
        var index = (Math.Max(laneNumber, 1) - 1) % laneCount;
        return Get(PaletteColour.Lane1 + index);
    }

    private static Vector4[] CreateOfficial()
    {
        var names = Enum.GetValues<PaletteColour>();
        var colours = new Vector4[names.Length];

        foreach (var name in names)
            colours[(int)name] = HexColour.Parse(OfficialText(name));

        return colours;
    }

    private static string OfficialText(PaletteColour name) => name switch
    {
        PaletteColour.SurfaceCanvas => "#0D0A18FF",
        PaletteColour.SurfaceSidebar => "#130E21FF",
        PaletteColour.SurfaceCard => "#1B162BFF",
        PaletteColour.SurfaceRaised => "#2A223CFF",
        PaletteColour.SurfaceInput => "#120E20FF",
        PaletteColour.SurfaceBadge => "#241B36FF",
        PaletteColour.SurfaceSelected => "#C38AF8FF",
        PaletteColour.ButtonPrimary => "#8540D0FF",
        PaletteColour.ButtonSecondary => "#2B233DFF",
        PaletteColour.ButtonStart => "#10735CFF",
        PaletteColour.ButtonCancel => "#BB3F59FF",
        PaletteColour.ButtonSkip => "#C99B4AFF",
        PaletteColour.AccentLavender => "#C38AF8FF",
        PaletteColour.AccentViolet => "#A957E9FF",
        PaletteColour.AccentOrchid => "#E174F2FF",
        PaletteColour.BrandPurple => "#A02BE3FF",
        PaletteColour.BrandDeepPurple => "#64229FFF",
        PaletteColour.BrandGlow => "#DE45F7FF",
        PaletteColour.TextPrimary => "#F5F0FCFF",
        PaletteColour.TextSecondary => "#D2C8E3FF",
        PaletteColour.TextMuted => "#A89BBCFF",
        PaletteColour.TextDisabled => "#817491FF",
        PaletteColour.BorderDefault => "#48375DFF",
        PaletteColour.BorderSubtle => "#30243FFF",
        PaletteColour.FeedbackSuccess => "#6DCCAAFF",
        PaletteColour.FeedbackWarning => "#E0B75DFF",
        PaletteColour.FeedbackError => "#E06C8AFF",
        PaletteColour.Lane1 => "#DD4A4AFF",
        PaletteColour.Lane2 => "#4A90E2FF",
        PaletteColour.Lane3 => "#4AD24AFF",
        PaletteColour.Lane4 => "#D2D24AFF",
        PaletteColour.Lane5 => "#D24AC0FF",
        PaletteColour.Lane6 => "#4A80D2FF",
        PaletteColour.Lane7 => "#FF6666FF",
        PaletteColour.Lane8 => "#B0B0B0FF",
        PaletteColour.Lane9 => "#FFC040FF",
        PaletteColour.Lane10 => "#40FFFFFF",
        _ => throw new ArgumentOutOfRangeException(nameof(name), name, "This palette colour has no official value."),
    };
}
