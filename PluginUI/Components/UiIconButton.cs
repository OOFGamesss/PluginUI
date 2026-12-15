using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiIconButton
{
    public static bool Draw(string id, FontAwesomeIcon icon, string tooltip, Variant variant = Variant.Secondary)
    {
        using var idScope = ImRaii.PushId(id);

        var size = new Vector2(Scaled.HeightFor(Tokens.ControlHeight));
        var clicked = ImGui.InvisibleButton("##button", size);
        var min = ImGui.GetItemRectMin();
        var max = ImGui.GetItemRectMax();
        var isDisabled = Interaction.IsDisabled;
        var colours = isDisabled ? VariantColours.Disabled() : VariantColours.For(variant);

        Paint.Fill(min, max, Interaction.Shade(colours.Fill), Tokens.ControlRounding);
        if (variant == Variant.Secondary && !isDisabled)
            Paint.Outline(min, max, Palette.Get(PaletteColour.BorderDefault), Tokens.ControlRounding);

        Paint.Icon((min + max) * 0.5f, IconSize.Small, icon, colours.Label);
        UiTooltip.ForLastItem(tooltip);
        return clicked;
    }
}
