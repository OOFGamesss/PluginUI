using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI.Components;

internal static class PlainIconButton
{
    private const float BoxSize = 21f;

    internal static float ScaledSize => Scaled.Px(BoxSize);

    internal static bool Draw(string id, Vector2 position, FontAwesomeIcon icon, string tooltip)
    {
        using var idScope = ImRaii.PushId(id);

        var size = new Vector2(ScaledSize);
        ImGui.SetCursorScreenPos(position);
        var clicked = ImGui.InvisibleButton("##action", size);
        var colour = Interaction.IsDisabled
            ? Palette.Get(PaletteColour.TextDisabled)
            : Interaction.Shade(Palette.Get(PaletteColour.AccentLavender));

        if (ImGui.IsItemHovered())
            Paint.Fill(position, position + size, Interaction.Hovered(Palette.Get(PaletteColour.SurfaceRaised)), Tokens.RowRounding);

        Paint.Icon(position + (size * 0.5f), IconSize.Small, icon, colour);
        UiTooltip.ForLastItem(tooltip);
        return clicked;
    }
}
