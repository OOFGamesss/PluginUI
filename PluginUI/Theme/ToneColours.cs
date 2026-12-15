using System.Numerics;

namespace PluginUI.Theme;

internal static class ToneColours
{
    internal static Vector4 For(Tone tone) => Palette.Get(NameFor(tone));

    private static PaletteColour NameFor(Tone tone) => tone switch
    {
        Tone.Primary => PaletteColour.TextPrimary,
        Tone.Muted => PaletteColour.TextMuted,
        Tone.Disabled => PaletteColour.TextDisabled,
        Tone.Accent => PaletteColour.AccentLavender,
        Tone.Strong => PaletteColour.AccentViolet,
        Tone.Highlight => PaletteColour.ButtonSkip,
        Tone.Success => PaletteColour.FeedbackSuccess,
        Tone.Warning => PaletteColour.FeedbackWarning,
        Tone.Error => PaletteColour.FeedbackError,
        _ => PaletteColour.TextSecondary,
    };
}
