using System.Numerics;
using Dalamud.Bindings.ImGui;
using PluginUI.Theme;

namespace PluginUI.Drawing;

internal static class Interaction
{
    internal static bool IsDisabled
    {
        get
        {
            var flags = ImGui.GetCurrentContext().CurrentItemFlags;
            return (flags & ImGuiItemFlags.Disabled) != 0;
        }
    }

    internal static Vector4 Shade(Vector4 colour)
    {
        if (ImGui.IsItemActive())
            return Pressed(colour);

        if (ImGui.IsItemHovered())
            return Hovered(colour);

        return colour;
    }

    internal static Vector4 Hovered(Vector4 colour) =>
        Mix(colour, Palette.Get(PaletteColour.TextPrimary), Tokens.HoverMix);

    internal static Vector4 Pressed(Vector4 colour) =>
        Mix(colour, Palette.Get(PaletteColour.SurfaceCanvas), Tokens.PressMix);

    internal static Vector4 WithOpacity(Vector4 colour, float opacity) =>
        new(colour.X, colour.Y, colour.Z, colour.W * opacity);

    private static Vector4 Mix(Vector4 colour, Vector4 target, float amount)
    {
        var mixed = Vector4.Lerp(colour, target, amount);
        return new Vector4(mixed.X, mixed.Y, mixed.Z, colour.W);
    }
}
