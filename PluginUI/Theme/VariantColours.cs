using System.Numerics;

namespace PluginUI.Theme;

internal readonly record struct VariantColours(Vector4 Fill, Vector4 Label)
{
    internal static VariantColours For(Variant variant) => variant switch
    {
        Variant.Primary => Create(PaletteColour.ButtonPrimary, PaletteColour.TextPrimary),
        Variant.Positive => Create(PaletteColour.ButtonSecondary, PaletteColour.FeedbackSuccess),
        Variant.Success => Create(PaletteColour.ButtonStart, PaletteColour.TextPrimary),
        Variant.Warning => Create(PaletteColour.ButtonSkip, PaletteColour.SurfaceCanvas),
        Variant.Danger => Create(PaletteColour.ButtonCancel, PaletteColour.TextPrimary),
        Variant.Accent => Create(PaletteColour.AccentLavender, PaletteColour.SurfaceCanvas),
        Variant.Plain => Create(PaletteColour.SurfaceCard, PaletteColour.TextSecondary),
        _ => Create(PaletteColour.ButtonSecondary, PaletteColour.TextPrimary),
    };

    internal static VariantColours Disabled() => Create(PaletteColour.ButtonSecondary, PaletteColour.TextMuted);

    private static VariantColours Create(PaletteColour fill, PaletteColour label)
    {
        var fillColour = Palette.Get(fill);
        var labelColour = Palette.Get(label);
        return new VariantColours(fillColour, labelColour);
    }
}
